using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using HubLink.Models;

namespace HubLink.Services;

public class CsvExportService
{
    /// <summary>
    /// Exports shipments to CSV matching Performance Task 5 specs:
    /// Headers: TrackingNumber,Origin,Destination,Status,LastUpdatedUtc
    /// </summary>
    public async Task ExportShipmentsAsync(string filePath, IEnumerable<ShipmentRecord> shipments)
    {
        var sb = new StringBuilder();

        // 1. Mandatory Header Row
        sb.AppendLine("TrackingNumber,Origin,Destination,Status,LastUpdatedUtc");

        // 2. Data Rows
        foreach (var s in shipments)
        {
            var line = string.Join(",",
                EscapeCsvField(s.TrackingNumber),
                EscapeCsvField(s.Origin),
                EscapeCsvField(s.Destination),
                EscapeCsvField(s.Status),
                EscapeCsvField(s.LastUpdatedUtc)
            );
            sb.AppendLine(line);
        }

        // 3. Asynchronously write to file
        await File.WriteAllTextAsync(filePath, sb.ToString(), Encoding.UTF8);
    }

    /// <summary>
    /// RFC 4180 standard escaping: If a field contains a comma, quote, or newline,
    /// double-up existing quotes and wrap the whole field in quotes.
    /// </summary>
    public static string EscapeCsvField(string? field)
    {
        if (string.IsNullOrEmpty(field))
            return string.Empty;

        if (field.Contains(',') || field.Contains('"') || field.Contains('\r') || field.Contains('\n'))
        {
            return $"\"{field.Replace("\"", "\"\"")}\"";
        }

        return field;
    }
}