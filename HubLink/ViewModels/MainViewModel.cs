using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HubLink.Models;
using HubLink.Services;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace HubLink.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly IShipmentApiService _apiService;
    private readonly CsvExportService _csvExportService;
    private List<ShipmentRecord> _allRetrievedShipments = new();

    // 1. Connection & Endpoint Properties
    [ObservableProperty]
    private string _baseUrl = "http://127.0.0.1:5080";

    [ObservableProperty]
    private string _branchCode = "BR-001";

    [ObservableProperty]
    private string _selectedTestMode = "normal";

    public List<string> AvailableTestModes { get; } = new()
    {
        "normal",
        "empty",
        "bad-request",
        "server-error",
        "invalid-json",
        "delay"
    };

    // 2. Status Filtering Properties
    [ObservableProperty]
    private string _selectedStatusFilter = "All";

    public List<string> AvailableFilters { get; } = new()
    {
        "All",
        "Pending",
        "InTransit",
        "Delivered",
        "Exception"
    };

    // 3. Operational Summary Metrics (OR-04)
    [ObservableProperty]
    private int _totalRetrieved;

    [ObservableProperty]
    private int _pendingCount;

    [ObservableProperty]
    private int _inTransitCount;

    [ObservableProperty]
    private int _deliveredCount;

    [ObservableProperty]
    private int _exceptionCount;

    // 4. Loading & Feedback State
    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _hasRetrievedData;

    [ObservableProperty]
    private bool _isDataStale;

    [ObservableProperty]
    private string _feedbackMessage = "Ready. Configure settings and click 'Fetch / Refresh Shipments'.";

    [ObservableProperty]
    private string _feedbackType = "Info"; // "Info", "Success", "Warning", "Error"

    [ObservableProperty]
    private string _lastSuccessfulFetchTime = string.Empty;

    // 5. Filtered Display Collection
    public ObservableCollection<ShipmentRecord> DisplayedShipments { get; } = new();

    public MainViewModel() : this(new ShipmentApiService(), new CsvExportService())
    {
    }

    public MainViewModel(IShipmentApiService apiService, CsvExportService csvExportService)
    {
        _apiService = apiService;
        _csvExportService = csvExportService;
    }

    // Whenever the filter changes in the UI dropdown, re-filter automatically
    partial void OnSelectedStatusFilterChanged(string value)
    {
        ApplyStatusFilter();
    }

    // Command to Fetch / Refresh shipments from API
    [RelayCommand]
    public async Task FetchShipmentsAsync()
    {
        if (IsLoading)
            return;

        IsLoading = true;
        FeedbackType = "Info";
        FeedbackMessage = $"Connecting to {BaseUrl} for branch {BranchCode}...";

        try
        {
            var response = await _apiService.GetShipmentsAsync(
                BaseUrl,
                BranchCode,
                SelectedTestMode == "normal" ? null : SelectedTestMode);

            _allRetrievedShipments = response.Shipments ?? new List<ShipmentRecord>();
            HasRetrievedData = true;
            IsDataStale = false;
            LastSuccessfulFetchTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // Update operational summary counts (covers ALL retrieved records)
            UpdateOperationalSummary();

            // Apply active status filter to the visible list
            ApplyStatusFilter();

            if (_allRetrievedShipments.Count == 0)
            {
                FeedbackType = "Info";
                FeedbackMessage = $"Successfully retrieved 0 shipments for branch {response.BranchCode}. (No records found).";
            }
            else
            {
                FeedbackType = "Success";
                FeedbackMessage = $"Successfully retrieved {_allRetrievedShipments.Count} shipment(s) for branch {response.BranchCode}.";
            }
        }
        catch (ApiException ex)
        {
            FeedbackType = "Error";
            FeedbackMessage = $"Failed to retrieve shipments: {ex.Message}";

            if (HasRetrievedData)
            {
                IsDataStale = true; // Retain previous data but flag as stale (AC-05)
            }
        }
        catch (Exception ex)
        {
            FeedbackType = "Error";
            FeedbackMessage = $"Unexpected error: {ex.Message}";

            if (HasRetrievedData)
            {
                IsDataStale = true;
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void UpdateOperationalSummary()
    {
        TotalRetrieved = _allRetrievedShipments.Count;
        PendingCount = _allRetrievedShipments.Count(s => string.Equals(s.Status, "Pending", StringComparison.OrdinalIgnoreCase));
        InTransitCount = _allRetrievedShipments.Count(s => string.Equals(s.Status, "InTransit", StringComparison.OrdinalIgnoreCase));
        DeliveredCount = _allRetrievedShipments.Count(s => string.Equals(s.Status, "Delivered", StringComparison.OrdinalIgnoreCase));
        ExceptionCount = _allRetrievedShipments.Count(s => string.Equals(s.Status, "Exception", StringComparison.OrdinalIgnoreCase));
    }

    private void ApplyStatusFilter()
    {
        DisplayedShipments.Clear();

        IEnumerable<ShipmentRecord> filtered = _allRetrievedShipments;

        if (!string.IsNullOrWhiteSpace(SelectedStatusFilter) && !string.Equals(SelectedStatusFilter, "All", StringComparison.OrdinalIgnoreCase))
        {
            filtered = _allRetrievedShipments.Where(s => string.Equals(s.Status, SelectedStatusFilter, StringComparison.OrdinalIgnoreCase));
        }

        foreach (var item in filtered)
        {
            DisplayedShipments.Add(item);
        }
    }

    // Command to Export visible records to CSV
    [RelayCommand]
    public async Task ExportCsvAsync()
    {
        if (DisplayedShipments.Count == 0)
        {
            FeedbackType = "Warning";
            FeedbackMessage = "Export aborted: No shipment records are currently displayed to export.";
            return;
        }

        try
        {
            var fileName = $"HubLink_{BranchCode}_{SelectedStatusFilter}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            var exportPath = Path.Combine(desktopPath, fileName);

            try
            {
                await _csvExportService.ExportShipmentsAsync(exportPath, DisplayedShipments);
            }
            catch
            {
                // Fallback to application base directory if desktop folder is protected
                exportPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
                await _csvExportService.ExportShipmentsAsync(exportPath, DisplayedShipments);
            }

            FeedbackType = "Success";
            FeedbackMessage = $"Successfully exported {DisplayedShipments.Count} record(s) to CSV: {Path.GetFileName(exportPath)}";
        }
        catch (Exception ex)
        {
            FeedbackType = "Error";
            FeedbackMessage = $"CSV export failed: {ex.Message}";
        }
    }
}