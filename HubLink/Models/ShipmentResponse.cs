using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HubLink.Models;

public class ShipmentResponse
{
    [JsonPropertyName("branchCode")]
    public string BranchCode { get; set; } = string.Empty;

    [JsonPropertyName("shipments")]
    public List<ShipmentRecord> Shipments { get; set; } = new();
}

public class ApiErrorResponse
{
    [JsonPropertyName("error")]
    public string? Error { get; set; }
}