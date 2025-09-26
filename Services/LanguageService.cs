using TTS_API.Models;

namespace TTS_API.Services
{
    public class LanguageService
    {
        private readonly ILogger<LanguageService> _logger;

        // Language code normalization mapping
        private readonly Dictionary<string, string> _languageNormalization = new()
        {
            // English variations
            { "en", "en-US" },
            { "english", "en-US" },
            
            // Spanish variations
            { "es", "es-ES" },
            { "spanish", "es-ES" },
            { "esp", "es-ES" },
            
            // French variations
            { "fr", "fr-FR" },
            { "french", "fr-FR" },
            { "fra", "fr-FR" },
            
            // German variations
            { "de", "de-DE" },
            { "german", "de-DE" },
            { "deu", "de-DE" },
            
            // Italian variations
            { "it", "it-IT" },
            { "italian", "it-IT" },
            { "ita", "it-IT" },
            
            // Portuguese variations
            { "pt", "pt-BR" },
            { "portuguese", "pt-BR" },
            { "por", "pt-BR" },
            
            // Japanese variations
            { "ja", "ja-JP" },
            { "japanese", "ja-JP" },
            { "jpn", "ja-JP" },
            
            // Korean variations
            { "ko", "ko-KR" },
            { "korean", "ko-KR" },
            { "kor", "ko-KR" },
            
            // Chinese variations
            { "zh", "zh-CN" },
            { "chinese", "zh-CN" },
            { "chi", "zh-CN" },
            { "mandarin", "zh-CN" },
            { "cmn", "zh-CN" },
            
            // Russian variations
            { "ru", "ru-RU" },
            { "russian", "ru-RU" },
            { "rus", "ru-RU" },
            
            // Arabic variations
            { "ar", "ar-XA" },
            { "arabic", "ar-XA" },
            { "ara", "ar-XA" },
            
            // Hindi variations
            { "hi", "hi-IN" },
            { "hindi", "hi-IN" },
            { "hin", "hi-IN" },
            
            // Thai variations
            { "th", "th-TH" },
            { "thai", "th-TH" },
            { "tha", "th-TH" },
            
            // Vietnamese variations
            { "vi", "vi-VN" },
            { "vietnamese", "vi-VN" },
            { "vie", "vi-VN" },
            
            // Dutch variations
            { "nl", "nl-NL" },
            { "dutch", "nl-NL" },
            { "nld", "nl-NL" },
            
            // Swedish variations
            { "sv", "sv-SE" },
            { "swedish", "sv-SE" },
            { "swe", "sv-SE" },
            
            // Danish variations
            { "da", "da-DK" },
            { "danish", "da-DK" },
            { "dan", "da-DK" },
            
            // Norwegian variations
            { "no", "nb-NO" },
            { "norwegian", "nb-NO" },
            { "nor", "nb-NO" },
            
            // Finnish variations
            { "fi", "fi-FI" },
            { "finnish", "fi-FI" },
            { "fin", "fi-FI" },
            
            // Polish variations
            { "pl", "pl-PL" },
            { "polish", "pl-PL" },
            { "pol", "pl-PL" },
            
            // Turkish variations
            { "tr", "tr-TR" },
            { "turkish", "tr-TR" },
            { "tur", "tr-TR" }
        };

        // Language-specific optimized speech settings
        private readonly Dictionary<string, SpeechSettings> _languageSettings = new()
        {
            { "en-US", new SpeechSettings { SpeakingRate = 1.0, Pitch = 0.0, VolumeGainDb = 0.0 } },
            { "en-GB", new SpeechSettings { SpeakingRate = 0.95, Pitch = -1.0, VolumeGainDb = 0.0 } },
            { "en-AU", new SpeechSettings { SpeakingRate = 1.05, Pitch = 1.0, VolumeGainDb = 0.0 } },
            
            { "es-ES", new SpeechSettings { SpeakingRate = 1.1, Pitch = 2.0, VolumeGainDb = 0.0 } },
            { "es-US", new SpeechSettings { SpeakingRate = 1.05, Pitch = 1.5, VolumeGainDb = 0.0 } },
            
            { "fr-FR", new SpeechSettings { SpeakingRate = 0.9, Pitch = -1.0, VolumeGainDb = 0.0 } },
            { "fr-CA", new SpeechSettings { SpeakingRate = 0.95, Pitch = 0.0, VolumeGainDb = 0.0 } },
            
            { "de-DE", new SpeechSettings { SpeakingRate = 0.95, Pitch = -2.0, VolumeGainDb = 0.0 } },
            { "it-IT", new SpeechSettings { SpeakingRate = 1.05, Pitch = 1.0, VolumeGainDb = 0.0 } },
            { "pt-BR", new SpeechSettings { SpeakingRate = 1.0, Pitch = 0.5, VolumeGainDb = 0.0 } },
            { "pt-PT", new SpeechSettings { SpeakingRate = 0.95, Pitch = 0.0, VolumeGainDb = 0.0 } },
            
            { "ja-JP", new SpeechSettings { SpeakingRate = 0.85, Pitch = 3.0, VolumeGainDb = 0.0 } },
            { "ko-KR", new SpeechSettings { SpeakingRate = 0.9, Pitch = 2.0, VolumeGainDb = 0.0 } },
            
            { "zh-CN", new SpeechSettings { SpeakingRate = 0.9, Pitch = 1.0, VolumeGainDb = 0.0 } },
            { "zh-TW", new SpeechSettings { SpeakingRate = 0.9, Pitch = 1.5, VolumeGainDb = 0.0 } },
            
            { "ru-RU", new SpeechSettings { SpeakingRate = 0.85, Pitch = -3.0, VolumeGainDb = 0.0 } },
            { "ar-XA", new SpeechSettings { SpeakingRate = 0.9, Pitch = -1.0, VolumeGainDb = 0.0 } },
            { "hi-IN", new SpeechSettings { SpeakingRate = 0.95, Pitch = 2.0, VolumeGainDb = 0.0 } },
            { "th-TH", new SpeechSettings { SpeakingRate = 0.9, Pitch = 1.5, VolumeGainDb = 0.0 } },
            { "vi-VN", new SpeechSettings { SpeakingRate = 0.95, Pitch = 1.0, VolumeGainDb = 0.0 } },
            
            { "nl-NL", new SpeechSettings { SpeakingRate = 0.95, Pitch = -0.5, VolumeGainDb = 0.0 } },
            { "sv-SE", new SpeechSettings { SpeakingRate = 0.9, Pitch = -1.0, VolumeGainDb = 0.0 } },
            { "da-DK", new SpeechSettings { SpeakingRate = 0.9, Pitch = -0.5, VolumeGainDb = 0.0 } },
            { "nb-NO", new SpeechSettings { SpeakingRate = 0.9, Pitch = -1.5, VolumeGainDb = 0.0 } },
            { "fi-FI", new SpeechSettings { SpeakingRate = 0.85, Pitch = -1.0, VolumeGainDb = 0.0 } },
            { "pl-PL", new SpeechSettings { SpeakingRate = 0.95, Pitch = -1.0, VolumeGainDb = 0.0 } },
            { "tr-TR", new SpeechSettings { SpeakingRate = 1.0, Pitch = 0.5, VolumeGainDb = 0.0 } }
        };

        public LanguageService(ILogger<LanguageService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Normalize a language code to full Google Cloud TTS format
        /// </summary>
        public string NormalizeLanguageCode(string languageCode)
        {
            if (string.IsNullOrWhiteSpace(languageCode))
            {
                _logger.LogWarning("Empty language code provided, defaulting to en-US");
                return "en-US";
            }

            var normalized = languageCode.ToLowerInvariant().Trim();
            
            // Check if it's already in full format and supported
            if (normalized.Contains('-') && _languageSettings.ContainsKey(normalized))
            {
                _logger.LogDebug("Language code already normalized: {Original} -> {Normalized}", languageCode, normalized);
                return normalized;
            }

            // Try to normalize using mapping
            if (_languageNormalization.TryGetValue(normalized, out var mappedCode))
            {
                _logger.LogInformation("Language normalized: {Original} -> {Normalized}", languageCode, mappedCode);
                return mappedCode;
            }

            // If it contains a dash, try the base language
            if (normalized.Contains('-'))
            {
                var baseLanguage = normalized.Split('-')[0];
                if (_languageNormalization.TryGetValue(baseLanguage, out var baseMapped))
                {
                    _logger.LogInformation("Language normalized via base: {Original} -> {Normalized}", languageCode, baseMapped);
                    return baseMapped;
                }
            }

            // Fallback to English
            _logger.LogWarning("Unsupported language code '{Language}', falling back to en-US", languageCode);
            return "en-US";
        }

        /// <summary>
        /// Get optimized speech settings for a language
        /// </summary>
        public SpeechSettings GetOptimizedSettings(string languageCode, SpeechSettings? userSettings = null)
        {
            var normalizedCode = NormalizeLanguageCode(languageCode);
            
            // Start with language-specific defaults
            var settings = _languageSettings.TryGetValue(normalizedCode, out var defaultSettings) 
                ? defaultSettings 
                : new SpeechSettings { SpeakingRate = 1.0, Pitch = 0.0, VolumeGainDb = 0.0 };

            // Override with user settings if provided
            if (userSettings != null)
            {
                settings = new SpeechSettings
                {
                    SpeakingRate = userSettings.SpeakingRate > 0 ? userSettings.SpeakingRate : settings.SpeakingRate,
                    Pitch = userSettings.Pitch,
                    VolumeGainDb = userSettings.VolumeGainDb
                };
                
                _logger.LogDebug("Applied user settings for {Language}: Rate={Rate}, Pitch={Pitch}, Volume={Volume}", 
                    normalizedCode, settings.SpeakingRate, settings.Pitch, settings.VolumeGainDb);
            }
            else
            {
                _logger.LogDebug("Using optimized settings for {Language}: Rate={Rate}, Pitch={Pitch}, Volume={Volume}", 
                    normalizedCode, settings.SpeakingRate, settings.Pitch, settings.VolumeGainDb);
            }

            return settings;
        }

        /// <summary>
        /// Get all supported languages with their details
        /// </summary>
        public List<SupportedLanguage> GetAllSupportedLanguages()
        {
            return _languageSettings.Select(kvp => new SupportedLanguage
            {
                Code = kvp.Key,
                Name = GetLanguageName(kvp.Key),
                DefaultSettings = kvp.Value
            }).OrderBy(l => l.Name).ToList();
        }

        /// <summary>
        /// Check if a language is supported
        /// </summary>
        public bool IsLanguageSupported(string languageCode)
        {
            var normalized = NormalizeLanguageCode(languageCode);
            var isSupported = _languageSettings.ContainsKey(normalized);
            
            _logger.LogDebug("Language support check: {Original} -> {Normalized} = {Supported}", 
                languageCode, normalized, isSupported ? "SUPPORTED" : "NOT SUPPORTED");
                
            return isSupported;
        }

        /// <summary>
        /// Get display name for a language code
        /// </summary>
        private string GetLanguageName(string languageCode)
        {
            return languageCode switch
            {
                "en-US" => "English (United States)",
                "en-GB" => "English (United Kingdom)",
                "en-AU" => "English (Australia)",
                "es-ES" => "Spanish (Spain)",
                "es-US" => "Spanish (United States)",
                "fr-FR" => "French (France)",
                "fr-CA" => "French (Canada)",
                "de-DE" => "German (Germany)",
                "it-IT" => "Italian (Italy)",
                "pt-BR" => "Portuguese (Brazil)",
                "pt-PT" => "Portuguese (Portugal)",
                "ja-JP" => "Japanese (Japan)",
                "ko-KR" => "Korean (South Korea)",
                "zh-CN" => "Chinese (Simplified)",
                "zh-TW" => "Chinese (Traditional)",
                "ru-RU" => "Russian (Russia)",
                "ar-XA" => "Arabic (Modern Standard)",
                "hi-IN" => "Hindi (India)",
                "th-TH" => "Thai (Thailand)",
                "vi-VN" => "Vietnamese (Vietnam)",
                "nl-NL" => "Dutch (Netherlands)",
                "sv-SE" => "Swedish (Sweden)",
                "da-DK" => "Danish (Denmark)",
                "nb-NO" => "Norwegian (Norway)",
                "fi-FI" => "Finnish (Finland)",
                "pl-PL" => "Polish (Poland)",
                "tr-TR" => "Turkish (Turkey)",
                _ => languageCode
            };
        }
    }
}
