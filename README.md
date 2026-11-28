# HubLink - Regional Logistics Data Exchange
**Course**: ITSD81 - Desktop Application Development  
**Unit**: V - External Services, Async Processing & Reporting  
**Team Members**: Abcede, Airesh Shine A. & Palasan, Shanice D.  

HubLink is a modern cross-platform desktop application built with **C#**, **.NET 10**, and **Avalonia UI** adhering strictly to the **Model-View-ViewModel (MVVM)** pattern. It retrieves, filters, summarizes, and exports regional shipment records from a centralized logistics REST API.

---

## Features
- **Asynchronous HTTP Client**: Non-blocking network requests using `HttpClient` with a configurable 5-second timeout.
- **Configurable Endpoints**: Base URL and Branch Code (`BR-001`, `BR-002`, `BR-003`, `BR-999`) can be configured directly via the UI.
- **Controlled Test Modes**: Integrated dropdown to test `normal`, `empty`, `bad-request`, `server-error`, `invalid-json`, and `delay` test modes.
- **Operational Summary**: Dynamic metric dashboard displaying Total, Pending, In Transit, Delivered, and Exception counts across all branch records.
- **In-Memory Status Filtering**: Quick filtering by status without sending duplicate HTTP requests.
- **Error Recovery & Stale Data Awareness**: Retains previously loaded data with a visual warning badge if a refresh fails.
- **RFC 4180 CSV Export**: Exports currently displayed records to CSV with exact column ordering and proper comma/quote escaping.

---

## Prerequisites
- [.NET 8, 9, or 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022 (with .NET desktop development workload)
- HubLink Local Server package (provided by instructor)

---

## How to Run the Application

### 1. Start the Central API Service
1. Locate the extracted **HubLink Local Server** package on your machine.
2. Double-click `Start-HubLink.cmd` to start the service.
3. Keep the service window open (listening on `http://127.0.0.1:5080`).

### 2. Run the HubLink Desktop Client
**Via Visual Studio**:
1. Open `HubLink.slnx` or `HubLink.csproj` in Visual Studio.
2. Press `F5` or click **Debug > Start Debugging**.

**Via .NET CLI**:
```powershell
cd HubLink
dotnet restore
dotnet run
```

---

## Project Structure
- `Models/`: Data contracts (`ShipmentRecord.cs`, `ShipmentResponse.cs`).
- `Services/`: Network communication (`ShipmentApiService.cs`), custom errors (`ApiException.cs`), and file operations (`CsvExportService.cs`).
- `ViewModels/`: Application state, asynchronous commands, filtering, and summary calculations (`MainViewModel.cs`).
- `MainWindow.axaml`: Accessible Avalonia UI layout and data bindings.
