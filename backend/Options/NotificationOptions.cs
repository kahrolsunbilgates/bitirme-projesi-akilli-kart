using System.ComponentModel.DataAnnotations;

namespace backend.Options;

public sealed class NotificationOptions
{
    public const string SectionName = "Notifications";

    [Required]
    public string ApiKey { get; set; } = string.Empty;
}
