using System.Threading;
using System.Threading.Tasks;
using HubLink.Models;

namespace HubLink.Services;

public interface IShipmentApiService
{
    Task<ShipmentResponse> GetShipmentsAsync(
        string baseUrl,
        string branchCode,
        string? testMode = null,
        CancellationToken cancellationToken = default);
}