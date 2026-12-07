using System;
using System.Collections.Generic;
using System.Linq;
using Core.Domain;

namespace Core.Reports;

public static class ReportService
{
    // 1. Топ клієнтів за загальною сумою замовлень
    public static IReadOnlyList<CustomerSummary> TopCustomers(
        IEnumerable<Order> source,
        int n) =>
        source.GroupBy(
                order => order.CustomerId,
                StringComparer.OrdinalIgnoreCase)
            .Select(group => new CustomerSummary(
                group.Key,
                group.Count(),
                group.Sum(order => order.Total)))
            .OrderByDescending(summary => summary.Total)
            .ThenBy(summary => summary.CustomerId, StringComparer.Ordinal)
            .Take(n)
            .ToList();

    // 2. Замовлення, сума яких перевищує задане значення
    public static IReadOnlyList<OrderReportLine> HighValue(
        IEnumerable<Order> source,
        decimal threshold) =>
        source.Where(order => order.Total > threshold)
            .OrderByDescending(order => order.Total)
            .ThenBy(order => order.Id, StringComparer.Ordinal)
            .Select(order => new OrderReportLine(
                order.Id,
                order.CustomerId,
                order.Total,
                order.IsConfirmed))
            .ToList();

    // 3. Групування замовлень за статусом
    public static IReadOnlyList<OrderStatusSummary> ByStatus(
        IEnumerable<Order> source) =>
        source.GroupBy(
                order => order.IsConfirmed
                    ? "Підтверджено"
                    : "Не підтверджено",
                StringComparer.OrdinalIgnoreCase)
            .Select(group => new OrderStatusSummary(
                group.Key,
                group.Count(),
                group.Sum(order => order.Total)))
            .OrderByDescending(summary => summary.Total)
            .ThenBy(summary => summary.Status, StringComparer.Ordinal)
            .ToList();

    // 4. Підсумкові показники замовлень
    public static (
        int Items,
        decimal Total,
        decimal Average,
        decimal Max) Totals(IEnumerable<Order> source)
    {
        var list = source.ToList();

        return list.Count == 0
            ? (0, 0m, 0m, 0m)
            : (
                list.Count,
                list.Sum(order => order.Total),
                list.Average(order => order.Total),
                list.Max(order => order.Total));
    }
}
