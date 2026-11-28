# HubLink - Acceptance Scenarios Verification Checklist

**Course**: ITSD81 - Desktop Application Development  
**Assessment**: Performance Task 5: HubLink - Regional Logistics Data Exchange  
**Collaboration**: Pair Activity  

---

## Acceptance Scenarios Status Summary

| Scenario ID | Description | How It Was Checked | Verification Result |
|:---:|:---|:---|:---:|
| **AC-01** | Retrieve shipment information from API for configured branch | Sent GET request to `http://127.0.0.1:5080/api/shipments?branchCode=BR-001`. Verified that all 5 shipments loaded into the data grid with correct properties. | **PASSED** |
| **AC-02** | Apply different shipment status filters | Filtered by `Pending`, `InTransit`, `Delivered`, and `Exception`. Verified that only matching records appear, and selecting `All` restores all 5 records. | **PASSED** |
| **AC-03** | Examine operational summary | Verified that for `BR-001`, Total = 5, Pending = 1, InTransit = 2, Delivered = 1, Exception = 1. Verified summary cards reflect all retrieved records even when filtered. | **PASSED** |
| **AC-04** | Refresh information from service asynchronously | Clicked 'Fetch / Refresh'. Verified loading indicator displays, desktop window remains responsive, and new data updates upon completion. | **PASSED** |
| **AC-05** | Service failure, request timeout, and error handling | 1. Tested stopped server (Connection refused).<br>2. Tested `server-error` (HTTP 500) and `bad-request` (HTTP 400).<br>3. Tested `delay` mode (timed out at 5s).<br>4. Verified previous records stay visible with "Previously loaded data (Refresh failed)" stale badge. | **PASSED** |
| **AC-06** | Handle empty or invalid response | 1. Tested `BR-999` and `mode=empty`: Treated as valid empty result (0 shipments, not error).<br>2. Tested `mode=invalid-json`: Handled gracefully as JSON deserialization error with user feedback. | **PASSED** |
| **AC-07** | Export shipments to CSV while filter is active | Filtered by `InTransit` (2 records). Exported to CSV and verified the file contains only the 2 displayed rows and the exact 5 column headers. | **PASSED** |
| **AC-08** | Attempt export with no records available | Cleared records / switched to `BR-999` (0 shipments) and clicked Export. Application communicated warning and aborted without creating an empty file. | **PASSED** |

---

## Conclusion
All 8 acceptance scenarios (AC-01 through AC-08) and mandatory operational rules (OR-01 through OR-10) have been fully implemented, tested, and verified.