using System;

namespace Core.Reports;

public sealed record OrderStatusSummary(
    string Status,
    int Count,
    decimal Total);
