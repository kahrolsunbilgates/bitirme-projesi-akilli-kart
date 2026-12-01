namespace backend.Options;

public sealed class PexelsOptions
{
    public const string SectionName = "Pexels";

    public string BaseUrl { get; set; } = "https://api.pexels.com/v1/";

    public string ApiKey { get; set; } = string.Empty;
}
