using System.ComponentModel.DataAnnotations;

namespace TTS_API.Models
{
    public class TTSRequest
    {
        [Required]
        [MaxLength(5000)]
        public string Text { get; set; } = string.Empty;
        
        [Required]
        public string Language { get; set; } = string.Empty;
        
        public string? Voice { get; set; }
        
        public SpeechSettings? Settings { get; set; }
    }

    public class SimpleTTSRequest
    {
        [Required]
        [MaxLength(5000)]
        public string Text { get; set; } = string.Empty;
        
        [Required]
        public string Language { get; set; } = string.Empty;
    }

    public record SpeechSettings
    {
        public double SpeakingRate { get; set; } = 1.0;
        public double Pitch { get; set; } = 0.0;
        public double VolumeGainDb { get; set; } = 0.0;
    }

    public class TTSResponse
    {
        public string AudioContent { get; set; } = string.Empty;
        public string CacheKey { get; set; } = string.Empty;
        public bool FromCache { get; set; } = false;
        public string Voice { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string NormalizedLanguage { get; set; } = string.Empty;
        public SpeechSettings UsedSettings { get; set; } = new();
        public TimeSpan GenerationTime { get; set; }
    }

    public class BatchTTSRequest
    {
        [Required]
        public List<SimpleTTSRequest> Requests { get; set; } = new();
        
        public bool UseCache { get; set; } = true;
    }

    public class BatchTTSResponse
    {
        public List<TTSResponse> Results { get; set; } = new();
        public List<TTSErrorResponse> Errors { get; set; } = new();
        public TimeSpan TotalTime { get; set; }
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
    }

    public class TTSErrorResponse
    {
        public string Error { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public int StatusCode { get; set; }
        public string? RequestId { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class LanguageSupportResponse
    {
        public string Language { get; set; } = string.Empty;
        public string NormalizedLanguage { get; set; } = string.Empty;
        public bool IsSupported { get; set; }
        public List<VoiceInfo> AvailableVoices { get; set; } = new();
        public SpeechSettings OptimizedSettings { get; set; } = new();
    }

    public class VoiceInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Quality { get; set; } = string.Empty; 
        public bool IsRecommended { get; set; } = false;
    }

    public class SupportedLanguage
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public SpeechSettings DefaultSettings { get; set; } = new();
    }

    public class CacheInfo
    {
        public int TotalEntries { get; set; }
        public long TotalSizeBytes { get; set; }
        public DateTime OldestEntry { get; set; }
        public DateTime NewestEntry { get; set; }
        public List<CacheEntry> RecentEntries { get; set; } = new();
    }

    public class CacheEntry
    {
        public string Key { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string TextPreview { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public long SizeBytes { get; set; }
    }

    public class HealthResponse
    {
        public string Status { get; set; } = string.Empty;
        public string Service { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string Version { get; set; } = string.Empty;
        public Dictionary<string, object> Details { get; set; } = new();
    }
}
