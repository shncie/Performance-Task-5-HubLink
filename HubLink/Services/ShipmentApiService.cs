using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using HubLink.Models;

namespace HubLink.Services;

public class ShipmentApiService : IShipmentApiService
{
    private readonly HttpClient _httpClient;

    public ShipmentApiService(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? new HttpClient
        {
            // Set client timeout to 5 seconds.
            // Notice: The 'delay' test mode waits 10s, so this satisfies AC-05 (timeout handling)!
            Timeout = TimeSpan.FromSeconds(5)
        };
    }

    public async Task<ShipmentResponse> GetShipmentsAsync(
        string baseUrl,
        string branchCode,
        string? testMode = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
            throw new ArgumentException("Service base address cannot be empty.", nameof(baseUrl));

        if (string.IsNullOrWhiteSpace(branchCode))
            throw new ArgumentException("Branch code cannot be empty.", nameof(branchCode));

        var cleanBaseUrl = baseUrl.Trim().TrimEnd('/');
        var cleanBranchCode = branchCode.Trim();

        // Build the request URI based on whether a test mode is selected
        string requestUri;
        if (!string.IsNullOrWhiteSpace(testMode) && !string.Equals(testMode, "normal", StringComparison.OrdinalIgnoreCase))
        {
            // Controlled test endpoint
            requestUri = $"{cleanBaseUrl}/api/test/shipments?branchCode={Uri.EscapeDataString(cleanBranchCode)}&mode={Uri.EscapeDataString(testMode)}";
        }
        else
        {
            // Normal shipment retrieval endpoint
            requestUri = $"{cleanBaseUrl}/api/shipments?branchCode={Uri.EscapeDataString(cleanBranchCode)}";
        }

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.GetAsync(requestUri, cancellationToken).ConfigureAwait(false);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ApiException("The request timed out. The external server took too long to respond.", null, ex);
        }
        catch (HttpRequestException ex)
        {
            throw new ApiException($"Unable to reach external shipment service at {cleanBaseUrl}. Please ensure the service is running.", null, ex);
        }
        catch (Exception ex)
        {
            throw new ApiException($"Connection error: {ex.Message}", null, ex);
        }

        var rawContent = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

        // Check for unsuccessful HTTP status (400, 500, etc.)
        if (!response.IsSuccessStatusCode)
        {
            string errorMessage = $"HTTP {(int)response.StatusCode} ({response.ReasonPhrase})";
            try
            {
                var errorObj = JsonSerializer.Deserialize<ApiErrorResponse>(rawContent);
                if (!string.IsNullOrWhiteSpace(errorObj?.Error))
                {
                    errorMessage = $"{errorMessage}: {errorObj.Error}";
                }
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(rawContent) && rawContent.Length < 200)
                {
                    errorMessage = $"{errorMessage}: {rawContent}";
                }
            }

            throw new ApiException(errorMessage, (int)response.StatusCode);
        }

        // Parse JSON response into application models
        try
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var result = JsonSerializer.Deserialize<ShipmentResponse>(rawContent, options);

            if (result == null || result.Shipments == null)
            {
                throw new ApiException("The response could not be interpreted as valid shipment information.");
            }

            return result;
        }
        catch (JsonException ex)
        {
            throw new ApiException("The service returned an invalid or unparseable JSON response.", (int)response.StatusCode, ex);
        }
    }
}