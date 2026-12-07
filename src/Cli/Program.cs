using System;
using System.IO;
using System.Linq;
using Core;
using Core.Abstractions;
using Core.Services;
using Core.Storage;
using Core.Events;
using Core.Domain;
using Core.Reports;



Console.OutputEncoding = System.Text.Encoding.UTF8;

bool useFile = args.Contains("--file");

string dataPath = Path.GetFullPath(
    Path.Combine(
        AppContext.BaseDirectory,
        "..",
        "..",
        "..",
        "..",
        "..",
        "data",
        "orders.json"));

IOrderStore store = useFile
    ? new FileOrderStore(dataPath)
    : new InMemoryOrderStore(SampleData.Orders());

OrderService service = new(store);

IReadOnlyList<Order> items = service.All();

string command = args.FirstOrDefault(
    a => !a.StartsWith("--")) ?? "report-top";

switch (command)
{
    case "report-top":
        PrintCustomers(ReportService.TopCustomers(items, 5));
        break;

    case "report-high":
        PrintOrders(ReportService.HighValue(items, 500m));
        break;

    case "report-groups":
        foreach (var group in ReportService.ByStatus(items))
        {
            Console.WriteLine(
                $"{group.Status,-20} замовлень: {group.Count,3} " +
                $"сума: {group.Total,10:F2} грн");
        }
        break;

    case "report-sum":
        {
            var totals = ReportService.Totals(items);

            Console.WriteLine(
                $"Замовлень: {totals.Items}, " +
                $"загальна сума: {totals.Total:F2} грн, " +
                $"середній чек: {totals.Average:F2} грн, " +
                $"максимальне замовлення: {totals.Max:F2} грн");
            break;
        }

    case "demo-deferred":
        {
            var demo = DeferredExecutionDemo.Run();

            Console.WriteLine($"До зміни джерела: {demo.Before}");
            Console.WriteLine($"Після додавання замовлення: {demo.After}");
            Console.WriteLine(
                $"Елементів у знімку після очищення джерела: {demo.SnapshotCount}");
            Console.WriteLine(
                $"Елементів у джерелі після очищення: {demo.SourceCount}");
            break;
        }

    case "demo-empty":
        {
            Order[] empty = [];

            var emptyReport = ReportService.HighValue(empty, 500m);
            var emptyTotals = ReportService.Totals(empty);

            Console.WriteLine($"Замовлень у звіті: {emptyReport.Count}");
            Console.WriteLine(
                $"Замовлень: {emptyTotals.Items}, " +
                $"загальна сума: {emptyTotals.Total:F2} грн, " +
                $"середній чек: {emptyTotals.Average:F2} грн, " +
                $"максимальне замовлення: {emptyTotals.Max:F2} грн");
            break;
        }

    case "demo-events":
        RunEventsDemo(service);
        break;

    default:
        Console.WriteLine(
            "Доступні команди: report-top, report-high, " +
            "report-groups, report-sum, demo-deferred, demo-empty, demo-events");
        break;
}

static void PrintCustomers(IReadOnlyList<CustomerSummary> customers)
{
    Console.WriteLine("Клієнт      Замовлень       Загальна сума");

    foreach (var customer in customers)
    {
        Console.WriteLine(
            $"{customer.CustomerId,-12} {customer.OrdersCount,5} " +
            $"{customer.Total,18:F2} грн");
    }
}

static void PrintOrders(IReadOnlyList<OrderReportLine> orders)
{
    Console.WriteLine("Замовлення   Клієнт       Сума          Статус");

    foreach (var order in orders)
    {
        string status = order.IsConfirmed
            ? "Підтверджено"
            : "Не підтверджено";

        Console.WriteLine(
            $"{order.OrderId,-12} {order.CustomerId,-12} " +
            $"{order.Total,10:F2} грн  {status}");
    }
}

static void RunEventsDemo(OrderService service)
{
    string logPath = Path.Combine(
        AppContext.BaseDirectory,
        "logs",
        "app.log");

    Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);

    void OnOrderChanged(object? sender, OrderChangedEventArgs e)
    {
        string line =
            $"{e.At:HH:mm:ss} {e.Kind,-16} " +
            $"{e.OrderId} | позицій: {e.LinesCount} | " +
            $"сума: {e.Total:F2} грн";

        Console.WriteLine(line);

        File.AppendAllText(logPath, line + Environment.NewLine);
    }

    int changes = 0;

    EventHandler<OrderChangedEventArgs> counterHandler =
        (_, _) => changes++;

    service.Changed += OnOrderChanged;
    service.Changed += counterHandler;

    try
    {
        Order order = service.CreateOrder("C-DEMO");

        service.AddLine(
            order.Id,
            "P-DEMO",
            "Тестовий товар",
            100m,
            2);

        service.Confirm(order.Id);

        Console.WriteLine($"Отримано подій: {changes}");

        service.Changed -= OnOrderChanged;

        
    }
    finally
    {
        service.Changed -= OnOrderChanged;
        service.Changed -= counterHandler;
    }
}