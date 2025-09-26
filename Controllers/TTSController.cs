using Microsoft.AspNetCore.Mvc;
using TTS_API.Models;
using TTS_API.Services;

namespace TTS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TTSController : ControllerBase
    {
        private readonly TTSService _ttsService;
        private readonly ILogger<TTSController> _logger;

        public TTSController(TTSService ttsService, ILogger<TTSController> logger)
        {
            _ttsService = ttsService;
            _logger = logger;
        }

        [HttpPost("simple")]
        public async Task<ActionResult<TTSResponse>> GenerateSimpleSpeech([FromBody] SimpleTTSRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    return BadRequest(new TTSErrorResponse
                    {
                        Error = "Invalid request",
                        Details = errors,
                        StatusCode = 400
                    });
                }

                if (!_ttsService.IsLanguageSupported(request.Language))
                {
                    return BadRequest(new TTSErrorResponse
                    {
                        Error = "Language not supported",
                        Details = $"Language '{request.Language}' is not supported for TTS",
                        StatusCode = 400
                    });
                }

                var textPreview = request.Text.Length > 30 ? request.Text[..30] + "..." : request.Text;
                _logger.LogInformation("Processing TTS request for {Language}: {TextPreview}", request.Language, textPreview);

                var fullRequest = new TTSRequest
                {
                    Text = request.Text,
                    Language = request.Language
                };

                var response = await _ttsService.GenerateSpeechAsync(fullRequest);
                
                _logger.LogInformation("TTS completed successfully. Voice: {Voice}, Cached: {FromCache}", 
                    response.Voice, response.FromCache);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "TTS generation failed for language {Language}", request.Language);
                
                return StatusCode(500, new TTSErrorResponse
                {
                    Error = "Internal server error",
                    Details = "Failed to generate speech",
                    StatusCode = 500
                });
            }
        }

        [HttpPost]
        public async Task<ActionResult<TTSResponse>> GenerateSpeech([FromBody] TTSRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    return BadRequest(new TTSErrorResponse
                    {
                        Error = "Invalid request",
                        Details = errors,
                        StatusCode = 400
                    });
                }

                if (!_ttsService.IsLanguageSupported(request.Language))
                {
                    return BadRequest(new TTSErrorResponse
                    {
                        Error = "Language not supported",
                        Details = $"Language '{request.Language}' is not supported for TTS",
                        StatusCode = 400
                    });
                }

                var textPreview = request.Text.Length > 30 ? request.Text[..30] + "..." : request.Text;
                _logger.LogInformation("Advanced TTS request for {Language}: {TextPreview}", request.Language, textPreview);

                var response = await _ttsService.GenerateSpeechAsync(request);
                
                _logger.LogInformation("TTS completed. Voice: {Voice}, Cached: {FromCache}", 
                    response.Voice, response.FromCache);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "TTS generation failed for {Language}", request.Language);
                
                return StatusCode(500, new TTSErrorResponse
                {
                    Error = "Internal server error",
                    Details = "Failed to generate speech",
                    StatusCode = 500
                });
            }
        }

        [HttpGet("languages/{languageCode}")]
        public ActionResult<LanguageSupportResponse> CheckLanguageSupport(string languageCode)
        {
            try
            {
                var support = _ttsService.GetLanguageSupport(languageCode);
                return Ok(support);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking language support for {Language}", languageCode);
                
                return StatusCode(500, new TTSErrorResponse
                {
                    Error = "Internal server error",
                    Details = "Failed to check language support",
                    StatusCode = 500
                });
            }
        }

        [HttpGet("languages")]
        public ActionResult<List<LanguageSupportResponse>> GetSupportedLanguages()
        {
            try
            {
                var supportedLanguages = new List<string>
                {
                    "en-US", "en-GB", "en-AU", "es-ES", "es-US", "fr-FR", "fr-CA",
                    "de-DE", "it-IT", "pt-BR", "pt-PT", "ja-JP", "ko-KR", "zh-CN", "zh-TW",
                    "ru-RU", "ar-XA", "hi-IN", "th-TH", "vi-VN", "nl-NL", "sv-SE",
                    "da-DK", "nb-NO", "fi-FI", "pl-PL", "tr-TR"
                };

                var responses = supportedLanguages.Select(lang => _ttsService.GetLanguageSupport(lang)).ToList();
                
                _logger.LogInformation("Returning {Count} supported languages", responses.Count);
                return Ok(responses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting supported languages");
                
                return StatusCode(500, new TTSErrorResponse
                {
                    Error = "Internal server error",
                    Details = "Failed to get supported languages",
                    StatusCode = 500
                });
            }
        }

        [HttpPost("batch")]
        public async Task<ActionResult<BatchTTSResponse>> GenerateBatchSpeech([FromBody] BatchTTSRequest batchRequest)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                    return BadRequest(new TTSErrorResponse
                    {
                        Error = "Invalid batch request",
                        Details = errors,
                        StatusCode = 400
                    });
                }

                if (!batchRequest.Requests.Any())
                {
                    return BadRequest(new TTSErrorResponse
                    {
                        Error = "Empty batch request",
                        Details = "At least one request must be provided",
                        StatusCode = 400
                    });
                }

                const int maxBatchSize = 50;
                if (batchRequest.Requests.Count > maxBatchSize)
                {
                    return BadRequest(new TTSErrorResponse
                    {
                        Error = "Batch too large",
                        Details = $"Maximum {maxBatchSize} requests per batch",
                        StatusCode = 400
                    });
                }

                _logger.LogInformation("Processing batch TTS request with {Count} items", batchRequest.Requests.Count);

                var response = await _ttsService.GenerateBatchSpeechAsync(batchRequest);
                
                _logger.LogInformation("Batch TTS completed. Success: {Success}, Errors: {Errors}", 
                    response.SuccessCount, response.ErrorCount);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Batch TTS generation failed");
                
                return StatusCode(500, new TTSErrorResponse
                {
                    Error = "Internal server error",
                    Details = "Failed to process batch TTS request",
                    StatusCode = 500
                });
            }
        }

        [HttpGet("voices/{languageCode}")]
        public ActionResult<List<VoiceInfo>> GetVoicesForLanguage(string languageCode)
        {
            try
            {
                var support = _ttsService.GetLanguageSupport(languageCode);
                if (!support.IsSupported)
                {
                    return NotFound(new TTSErrorResponse
                    {
                        Error = "Language not supported",
                        Details = $"Language '{languageCode}' is not supported",
                        StatusCode = 404
                    });
                }

                return Ok(support.AvailableVoices);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting voices for {Language}", languageCode);
                
                return StatusCode(500, new TTSErrorResponse
                {
                    Error = "Internal server error",
                    Details = "Failed to get voices for language",
                    StatusCode = 500
                });
            }
        }

        [HttpDelete("cache")]
        public ActionResult ClearCache()
        {
            try
            {
                _ttsService.ClearCache();
                _logger.LogInformation("TTS cache cleared");
                
                return Ok(new { 
                    Message = "Cache cleared successfully",
                    Timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing cache");
                
                return StatusCode(500, new TTSErrorResponse
                {
                    Error = "Internal server error",
                    Details = "Failed to clear cache",
                    StatusCode = 500
                });
            }
        }

        [HttpGet("cache/info")]
        public ActionResult<CacheInfo> GetCacheInfo()
        {
            try
            {
                var cacheInfo = _ttsService.GetCacheInfo();
                return Ok(cacheInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cache info");
                
                return StatusCode(500, new TTSErrorResponse
                {
                    Error = "Internal server error",
                    Details = "Failed to get cache information",
                    StatusCode = 500
                });
            }
        }

        [HttpGet("health")]
        public ActionResult<HealthResponse> GetHealth()
        {
            try
            {
                var healthResponse = new HealthResponse
                {
                    Status = "Healthy",
                    Service = "TTS API",
                    Timestamp = DateTime.UtcNow,
                    Version = "2.0.0",
                    Details = new Dictionary<string, object>
                    {
                        { "SupportedLanguages", _ttsService.GetLanguageSupport("en-US") },
                        { "CacheInfo", _ttsService.GetCacheInfo() }
                    }
                };
                
                return Ok(healthResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Health check failed");
                
                return StatusCode(500, new HealthResponse
                {
                    Status = "Unhealthy",
                    Service = "TTS API",
                    Timestamp = DateTime.UtcNow,
                    Version = "2.0.0",
                    Details = new Dictionary<string, object>
                    {
                        { "Error", ex.Message }
                    }
                });
            }
        }
    }
}
