namespace OMBTAApi.Configuration;

public sealed class IConfigSettings
{
    public string OllamaModel { get; set; } = string.Empty;
    public string EmbeddingModel { get; set; } = string.Empty;
    public string BSBaseUrl { get; set; } = string.Empty;
    public string BSApiKey { get; set; } = string.Empty;
}
