using TTS_API.Models;

namespace TTS_API.Services
{
    public class VoiceService
    {
        private readonly ILogger<VoiceService> _logger;

        // Premium Neural2 and Standard voices for each language
        private readonly Dictionary<string, List<VoiceInfo>> _availableVoices = new()
        {
            {
                "en-US", new List<VoiceInfo>
                {
                    new() { Name = "en-US-Neural2-J", Gender = "MALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "en-US-Neural2-F", Gender = "FEMALE", Quality = "Neural2", IsRecommended = false },
                    new() { Name = "en-US-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = false },
                    new() { Name = "en-US-Standard-C", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "en-GB", new List<VoiceInfo>
                {
                    new() { Name = "en-GB-Neural2-B", Gender = "MALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "en-GB-Neural2-A", Gender = "FEMALE", Quality = "Neural2", IsRecommended = false },
                    new() { Name = "en-GB-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "en-AU", new List<VoiceInfo>
                {
                    new() { Name = "en-AU-Neural2-B", Gender = "MALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "en-AU-Neural2-A", Gender = "FEMALE", Quality = "Neural2", IsRecommended = false },
                    new() { Name = "en-AU-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "es-ES", new List<VoiceInfo>
                {
                    new() { Name = "es-ES-Neural2-B", Gender = "MALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "es-ES-Neural2-A", Gender = "FEMALE", Quality = "Neural2", IsRecommended = false },
                    new() { Name = "es-ES-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "es-US", new List<VoiceInfo>
                {
                    new() { Name = "es-US-Neural2-A", Gender = "FEMALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "es-US-Neural2-B", Gender = "MALE", Quality = "Neural2", IsRecommended = false },
                    new() { Name = "es-US-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "fr-FR", new List<VoiceInfo>
                {
                    new() { Name = "fr-FR-Neural2-B", Gender = "MALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "fr-FR-Neural2-A", Gender = "FEMALE", Quality = "Neural2", IsRecommended = false },
                    new() { Name = "fr-FR-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "fr-CA", new List<VoiceInfo>
                {
                    new() { Name = "fr-CA-Neural2-A", Gender = "FEMALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "fr-CA-Neural2-B", Gender = "MALE", Quality = "Neural2", IsRecommended = false },
                    new() { Name = "fr-CA-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "de-DE", new List<VoiceInfo>
                {
                    new() { Name = "de-DE-Neural2-B", Gender = "MALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "de-DE-Neural2-A", Gender = "FEMALE", Quality = "Neural2", IsRecommended = false },
                    new() { Name = "de-DE-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "it-IT", new List<VoiceInfo>
                {
                    new() { Name = "it-IT-Neural2-A", Gender = "FEMALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "it-IT-Neural2-C", Gender = "MALE", Quality = "Neural2", IsRecommended = false },
                    new() { Name = "it-IT-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "pt-BR", new List<VoiceInfo>
                {
                    new() { Name = "pt-BR-Neural2-A", Gender = "FEMALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "pt-BR-Neural2-B", Gender = "MALE", Quality = "Neural2", IsRecommended = false },
                    new() { Name = "pt-BR-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "pt-PT", new List<VoiceInfo>
                {
                    new() { Name = "pt-PT-Neural2-A", Gender = "FEMALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "pt-PT-Neural2-B", Gender = "MALE", Quality = "Neural2", IsRecommended = false },
                    new() { Name = "pt-PT-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "ja-JP", new List<VoiceInfo>
                {
                    new() { Name = "ja-JP-Neural2-B", Gender = "MALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "ja-JP-Neural2-A", Gender = "FEMALE", Quality = "Neural2", IsRecommended = false },
                    new() { Name = "ja-JP-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "ko-KR", new List<VoiceInfo>
                {
                    new() { Name = "ko-KR-Neural2-A", Gender = "FEMALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "ko-KR-Neural2-B", Gender = "MALE", Quality = "Neural2", IsRecommended = false },
                    new() { Name = "ko-KR-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "zh-CN", new List<VoiceInfo>
                {
                    new() { Name = "cmn-CN-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = true },
                    new() { Name = "cmn-CN-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "zh-TW", new List<VoiceInfo>
                {
                    new() { Name = "cmn-TW-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = true },
                    new() { Name = "cmn-TW-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "ru-RU", new List<VoiceInfo>
                {
                    new() { Name = "ru-RU-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = true },
                    new() { Name = "ru-RU-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "ar-XA", new List<VoiceInfo>
                {
                    new() { Name = "ar-XA-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = true },
                    new() { Name = "ar-XA-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "hi-IN", new List<VoiceInfo>
                {
                    new() { Name = "hi-IN-Neural2-A", Gender = "FEMALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "hi-IN-Neural2-B", Gender = "MALE", Quality = "Neural2", IsRecommended = false },
                    new() { Name = "hi-IN-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "th-TH", new List<VoiceInfo>
                {
                    new() { Name = "th-TH-Neural2-A", Gender = "FEMALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "th-TH-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "vi-VN", new List<VoiceInfo>
                {
                    new() { Name = "vi-VN-Neural2-A", Gender = "FEMALE", Quality = "Neural2", IsRecommended = true },
                    new() { Name = "vi-VN-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "nl-NL", new List<VoiceInfo>
                {
                    new() { Name = "nl-NL-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = true },
                    new() { Name = "nl-NL-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "sv-SE", new List<VoiceInfo>
                {
                    new() { Name = "sv-SE-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = true },
                    new() { Name = "sv-SE-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "da-DK", new List<VoiceInfo>
                {
                    new() { Name = "da-DK-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = true },
                    new() { Name = "da-DK-Standard-C", Gender = "MALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "nb-NO", new List<VoiceInfo>
                {
                    new() { Name = "nb-NO-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = true },
                    new() { Name = "nb-NO-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "fi-FI", new List<VoiceInfo>
                {
                    new() { Name = "fi-FI-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = true },
                    new() { Name = "fi-FI-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "pl-PL", new List<VoiceInfo>
                {
                    new() { Name = "pl-PL-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = true },
                    new() { Name = "pl-PL-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            },
            {
                "tr-TR", new List<VoiceInfo>
                {
                    new() { Name = "tr-TR-Standard-B", Gender = "MALE", Quality = "Standard", IsRecommended = true },
                    new() { Name = "tr-TR-Standard-A", Gender = "FEMALE", Quality = "Standard", IsRecommended = false }
                }
            }
        };

        public VoiceService(ILogger<VoiceService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Get the best voice for a language, optionally with specific preferences
        /// </summary>
        public VoiceInfo GetBestVoice(string languageCode, string? requestedVoice = null, string? preferredGender = null)
        {
            if (!_availableVoices.TryGetValue(languageCode, out var voices) || !voices.Any())
            {
                _logger.LogWarning("No voices available for language {Language}, falling back to en-US", languageCode);
                return GetBestVoice("en-US");
            }

            // If specific voice requested and available, use it
            if (!string.IsNullOrEmpty(requestedVoice))
            {
                var requestedVoiceInfo = voices.FirstOrDefault(v => v.Name.Equals(requestedVoice, StringComparison.OrdinalIgnoreCase));
                if (requestedVoiceInfo != null)
                {
                    _logger.LogInformation("Using requested voice: {Voice} for {Language}", requestedVoice, languageCode);
                    return requestedVoiceInfo;
                }
                _logger.LogWarning("Requested voice {Voice} not available for {Language}", requestedVoice, languageCode);
            }

            // Filter by preferred gender if specified
            var candidateVoices = voices;
            if (!string.IsNullOrEmpty(preferredGender))
            {
                var genderFiltered = voices.Where(v => v.Gender.Equals(preferredGender, StringComparison.OrdinalIgnoreCase)).ToList();
                if (genderFiltered.Any())
                {
                    candidateVoices = genderFiltered;
                    _logger.LogDebug("Filtered voices by gender {Gender} for {Language}: {Count} candidates", 
                        preferredGender, languageCode, candidateVoices.Count);
                }
            }

            // Prioritize: 1) Recommended Neural2, 2) Other Neural2, 3) Recommended Standard, 4) Other Standard
            var bestVoice = candidateVoices
                .OrderByDescending(v => v.IsRecommended)
                .ThenByDescending(v => v.Quality == "Neural2")
                .ThenBy(v => v.Name)
                .First();

            _logger.LogInformation("Selected best voice: {Voice} ({Quality}, {Gender}) for {Language}", 
                bestVoice.Name, bestVoice.Quality, bestVoice.Gender, languageCode);

            return bestVoice;
        }

        /// <summary>
        /// Get all available voices for a language
        /// </summary>
        public List<VoiceInfo> GetAvailableVoices(string languageCode)
        {
            if (!_availableVoices.TryGetValue(languageCode, out var voices))
            {
                _logger.LogDebug("No voices found for language {Language}", languageCode);
                return new List<VoiceInfo>();
            }

            _logger.LogDebug("Found {Count} voices for language {Language}", voices.Count, languageCode);
            return voices.ToList(); // Return a copy
        }

        /// <summary>
        /// Check if a specific voice is available for a language
        /// </summary>
        public bool IsVoiceAvailable(string languageCode, string voiceName)
        {
            if (!_availableVoices.TryGetValue(languageCode, out var voices))
                return false;

            var isAvailable = voices.Any(v => v.Name.Equals(voiceName, StringComparison.OrdinalIgnoreCase));
            _logger.LogDebug("Voice availability check: {Voice} for {Language} = {Available}", 
                voiceName, languageCode, isAvailable ? "AVAILABLE" : "NOT AVAILABLE");
                
            return isAvailable;
        }

        /// <summary>
        /// Get voice quality statistics
        /// </summary>
        public Dictionary<string, object> GetVoiceStatistics()
        {
            var totalVoices = _availableVoices.Values.SelectMany(v => v).Count();
            var neural2Count = _availableVoices.Values.SelectMany(v => v).Count(v => v.Quality == "Neural2");
            var standardCount = _availableVoices.Values.SelectMany(v => v).Count(v => v.Quality == "Standard");
            var recommendedCount = _availableVoices.Values.SelectMany(v => v).Count(v => v.IsRecommended);

            var languageCount = _availableVoices.Count;
            var genderStats = _availableVoices.Values.SelectMany(v => v)
                .GroupBy(v => v.Gender)
                .ToDictionary(g => g.Key, g => g.Count());

            return new Dictionary<string, object>
            {
                { "TotalVoices", totalVoices },
                { "SupportedLanguages", languageCount },
                { "Neural2Voices", neural2Count },
                { "StandardVoices", standardCount },
                { "RecommendedVoices", recommendedCount },
                { "GenderDistribution", genderStats }
            };
        }
    }
}
