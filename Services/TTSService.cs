using Microsoft.Extensions.Caching.Memory;
using TTS_API.Models;
using System.Text.Json;
using System.Diagnostics;

namespace TTS_API.Services
{
    public class TTSService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private readonly ILogger<TTSService> _logger;
        private readonly IConfiguration _configuration;
        private readonly LanguageService _languageService;
        private readonly VoiceService _voiceService;
        

        public TTSService(HttpClient httpClient, IMemoryCache cache, ILogger<TTSService> logger, IConfiguration configuration, LanguageService languageService, VoiceService voiceService)
        {
            _httpClient = httpClient;
            _cache = cache;
            _logger = logger;
            _configuration = configuration;
            _languageService = languageService;
            _voiceService = voiceService;
        }

        public async Task<TTSResponse> GenerateSpeechAsync(TTSRequest request)
        {
            var stopwatch = Stopwatch.StartNew();
            try
            {
                // Normalize language code
                var normalizedLanguage = _languageService.NormalizeLanguageCode(request.Language);
                
                // Get optimized voice
                var bestVoice = _voiceService.GetBestVoice(normalizedLanguage, request.Voice);
                
                // Get language-specific settings
                var optimizedSettings = _languageService.GetOptimizedSettings(normalizedLanguage, request.Settings);
                
                // Generate cache key
                var cacheKey = GenerateCacheKey(request.Text, normalizedLanguage, bestVoice.Name);
                
                // Check cache first
                if (_cache.TryGetValue(cacheKey, out string? cachedAudio))
                {
                    stopwatch.Stop();
                    _logger.LogInformation("Using cached TTS audio for {Language} -> {NormalizedLanguage} ({Duration}ms)", 
                        request.Language, normalizedLanguage, stopwatch.ElapsedMilliseconds);
                    
                    return new TTSResponse
                    {
                        AudioContent = cachedAudio!,
                        CacheKey = cacheKey,
                        FromCache = true,
                        Voice = bestVoice.Name,
                        Language = request.Language,
                        NormalizedLanguage = normalizedLanguage,
                        UsedSettings = optimizedSettings,
                        GenerationTime = stopwatch.Elapsed
                    };
                }

                _logger.LogInformation("Generating speech with Google Cloud TTS: {Voice} ({Quality}) for {Language} -> {NormalizedLanguage}", 
                    bestVoice.Name, bestVoice.Quality, request.Language, normalizedLanguage);

                // Build Google Cloud TTS request
                var apiKey = _configuration["GoogleCloud:ApiKey"];
                var ttsUrl = $"https://texttospeech.googleapis.com/v1/text:synthesize?key={apiKey}";
                
                var payload = new
                {
                    input = new { text = request.Text },
                    voice = new
                    {
                        languageCode = normalizedLanguage,
                        name = bestVoice.Name,
                        ssmlGender = bestVoice.Gender
                    },
                    audioConfig = new
                    {
                        audioEncoding = "MP3",
                        speakingRate = optimizedSettings.SpeakingRate,
                        pitch = optimizedSettings.Pitch,
                        volumeGainDb = optimizedSettings.VolumeGainDb,
                        effectsProfileId = new[] { "telephony-class-application" }
                    }
                };

                var jsonContent = JsonSerializer.Serialize(payload);
                var httpContent = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");
                
                var httpResponse = await _httpClient.PostAsync(ttsUrl, httpContent);
                
                if (!httpResponse.IsSuccessStatusCode)
                {
                    var errorContent = await httpResponse.Content.ReadAsStringAsync();
                    throw new Exception($"Google Cloud TTS API error: {httpResponse.StatusCode} - {errorContent}");
                }
                
                var responseContent = await httpResponse.Content.ReadAsStringAsync();
                var responseJson = JsonSerializer.Deserialize<JsonElement>(responseContent);
                var audioBase64 = responseJson.GetProperty("audioContent").GetString();

                // Cache the result (expires in 1 hour)
                _cache.Set(cacheKey, audioBase64, TimeSpan.FromHours(1));

                stopwatch.Stop();
                _logger.LogInformation("TTS generated successfully in {Duration}ms. Voice: {Voice}, Cached: {FromCache}", 
                    stopwatch.ElapsedMilliseconds, bestVoice.Name, false);

                return new TTSResponse
                {
                    AudioContent = audioBase64!,
                    CacheKey = cacheKey,
                    FromCache = false,
                    Voice = bestVoice.Name,
                    Language = request.Language,
                    NormalizedLanguage = normalizedLanguage,
                    UsedSettings = optimizedSettings,
                    GenerationTime = stopwatch.Elapsed
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error generating TTS for {Language} after {Duration}ms: {Error}", 
                    request.Language, stopwatch.ElapsedMilliseconds, ex.Message);
                throw;
            }
        }

        public bool IsLanguageSupported(string languageCode)
        {
            return _languageService.IsLanguageSupported(languageCode);
        }

        public LanguageSupportResponse GetLanguageSupport(string languageCode)
        {
            var normalizedLanguage = _languageService.NormalizeLanguageCode(languageCode);
            var isSupported = _languageService.IsLanguageSupported(languageCode);
            var voices = isSupported ? _voiceService.GetAvailableVoices(normalizedLanguage) : new List<VoiceInfo>();
            var optimizedSettings = isSupported ? _languageService.GetOptimizedSettings(normalizedLanguage) : new SpeechSettings();

            return new LanguageSupportResponse
            {
                Language = languageCode,
                NormalizedLanguage = normalizedLanguage,
                IsSupported = isSupported,
                AvailableVoices = voices,
                OptimizedSettings = optimizedSettings
            };
        }

        /// <summary>
        /// Generate speech for multiple texts in batch
        /// </summary>
        public async Task<BatchTTSResponse> GenerateBatchSpeechAsync(BatchTTSRequest batchRequest)
        {
            var stopwatch = Stopwatch.StartNew();
            var results = new List<TTSResponse>();
            var errors = new List<TTSErrorResponse>();
            
            _logger.LogInformation("Starting batch TTS generation for {Count} requests", batchRequest.Requests.Count);

            var tasks = batchRequest.Requests.Select(async (request, index) => 
            {
                try
                {
                    var ttsRequest = new TTSRequest
                    {
                        Text = request.Text,
                        Language = request.Language
                    };
                    
                    var result = await GenerateSpeechAsync(ttsRequest);
                    return (Success: true, Result: result, Error: (TTSErrorResponse?)null, Index: index);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Batch TTS error for request {Index}", index);
                    var error = new TTSErrorResponse
                    {
                        Error = "TTS Generation Failed",
                        Details = ex.Message,
                        StatusCode = 500,
                        RequestId = $"batch_{index}"
                    };
                    return (Success: false, Result: (TTSResponse?)null, Error: error, Index: index);
                }
            });
            
            var batchResults = await Task.WhenAll(tasks);
            
            foreach (var (success, result, error, index) in batchResults.OrderBy(r => r.Index))
            {
                if (success && result != null)
                {
                    results.Add(result);
                }
                else if (error != null)
                {
                    errors.Add(error);
                }
            }
            
            stopwatch.Stop();
            _logger.LogInformation("Batch TTS completed in {Duration}ms. Success: {Success}, Errors: {Errors}", 
                stopwatch.ElapsedMilliseconds, results.Count, errors.Count);
                
            return new BatchTTSResponse
            {
                Results = results,
                Errors = errors,
                TotalTime = stopwatch.Elapsed,
                SuccessCount = results.Count,
                ErrorCount = errors.Count
            };
        }
        
        public void ClearCache()
        {
            // Note: IMemoryCache doesn't have a direct way to clear all entries
            // In a production environment, you might want to use a distributed cache like Redis
            _logger.LogWarning("Cache clear requested - MemoryCache doesn't support selective clearing");
        }
        
        /// <summary>
        /// Get cache information (simplified for MemoryCache)
        /// </summary>
        public CacheInfo GetCacheInfo()
        {
            // MemoryCache doesn't expose internal statistics easily
            // In production, consider using a cache implementation that provides these metrics
            return new CacheInfo
            {
                TotalEntries = 0, // Not available with MemoryCache
                TotalSizeBytes = 0,
                OldestEntry = DateTime.UtcNow,
                NewestEntry = DateTime.UtcNow,
                RecentEntries = new List<CacheEntry>()
            };
        }


        private string GenerateCacheKey(string text, string language, string voice)
        {
            var textSample = text.Length > 50 ? text[..50] : text;
            var hashCode = Math.Abs(textSample.GetHashCode());
            return $"tts_{language}_{voice}_{hashCode:X}";
        }
    }
}
