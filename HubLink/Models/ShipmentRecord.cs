using System.Text.Json.Serialization;

namespace HubLink.Models;

public class ShipmentRecord
{
    [JsonPropertyName("trackingNumber")]
    public string TrackingNumber { get; set; } = string.Empty;

    [JsonPropertyName("branchCode")]
    public string BranchCode { get; set; } = string.Empty;

    [JsonPropertyName("origin")]
    public string Origin { get; set; } = string.Empty;

    [JsonPropertyName("destination")]
    public string Destination { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("lastUpdatedUtc")]
    public string LastUpdatedUtc { get; set; } = string.Empty;
}