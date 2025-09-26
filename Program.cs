using TTS_API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "TTS API", 
        Version = "v2.0.0",
        Description = "Google Cloud Text-to-Speech API with language normalization, voice optimization, and caching"
    });
});

// Add memory cache for TTS caching
builder.Services.AddMemoryCache();

// Add HttpClient for Google Cloud TTS API calls
builder.Services.AddHttpClient();

// Add our services
builder.Services.AddScoped<LanguageService>();
builder.Services.AddScoped<VoiceService>();
builder.Services.AddScoped<TTSService>();

// Add CORS for mobile app
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMobileApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Enable CORS
app.UseCors("AllowMobileApp");

// Comment out HTTPS redirect for easier mobile testing
// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Log startup info
app.Logger.LogInformation("TTS API started");
app.Logger.LogInformation("CORS enabled for mobile apps");

// Support Railway's dynamic port assignment
var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
app.Logger.LogInformation($"API running on port: {port}");

app.Run();
