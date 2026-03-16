using System.Text.Json.Serialization;

namespace DurableConditionals;

public sealed class Email
{
    [JsonPropertyName("email_id")]
    public string EmailId { get; set; } = string.Empty;
    [JsonPropertyName("email_content")]
    public string EmailContent { get; set; } = string.Empty;
}

public sealed class DetectionResult
{
    [JsonPropertyName("is_spam")]
    public bool IsSpam { get; set; }
    [JsonPropertyName("reason")]
    public string Reason { get; set; } = string.Empty;
}

public sealed class EmailResponse
{
    [JsonPropertyName("response")]
    public string Response { get; set; } = string.Empty;
}
