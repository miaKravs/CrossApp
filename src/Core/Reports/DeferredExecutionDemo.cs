using System;
using System.Collections.Generic;
using System.Linq;
using Core;
using Core.Domain;

namespace Core.Reports;

public static class DeferredExecutionDemo
{
    public static (
        int Before,
        int After,
        int SnapshotCount,
        int SourceCount) Run()
    {
        List<Order> source = SampleData.Orders().ToList();

        var query = source.Where(order => order.Total < 100m);

        int before = query.Count();

        Order added = Order.Create("TMP-001", "C-TMP");

        added.AddLine(
            "P-TMP",
            "Тестова позиція",
            30m,
            1);

        source.Add(added);

        int after = query.Count();

        var snapshot = query.ToList();

        source.Clear();

        return (
            before,
            after,
            snapshot.Count,
            source.Count);
    }
}
