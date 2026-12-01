using System.ComponentModel.DataAnnotations;

namespace backend.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    [MinLength(32)]
    public string SecretKey { get; set; } = string.Empty;

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    [Range(1, 43200)]
    public int AccessTokenExpireMinutes { get; set; } = 1440;
}
