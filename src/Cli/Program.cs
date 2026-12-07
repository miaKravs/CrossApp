using System;
using System.IO;
using System.Linq;
using Core;
using Core.Abstractions;
using Core.Services;
using Core.Storage;
using Core.Events;
using Core.Domain;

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

string logPath = Path.Combine(
    AppContext.BaseDirectory,
    "logs",
    "app.log");

Directory.CreateDirectory(
    Path.GetDirectoryName(logPath)!);

Console.WriteLine($"Сховище: {store.GetType().Name}");
Console.WriteLine();

Order silentOrder = service.CreateOrder("C-102");

void OnOrderChanged(
    object? sender,
    OrderChangedEventArgs e)
{
    string line =
        $"{e.At:HH:mm:ss} {e.Kind,-16} " +
        $"{e.OrderId} | позицій: {e.LinesCount} | " +
        $"сума: {e.Total:F2} грн";

    Console.WriteLine(line);

    try
    {
        File.AppendAllText(
            logPath,
            line + Environment.NewLine);
    }
    catch (IOException ex)
    {
        Console.WriteLine($"Помилка запису журналу: {ex.Message}");
    }
    catch (UnauthorizedAccessException ex)
    {
        Console.WriteLine($"Немає доступу до журналу: {ex.Message}");
    }
}

service.Changed += OnOrderChanged;

int changes = 0;

EventHandler<OrderChangedEventArgs> counterHandler =
    (_, _) => changes++;

service.Changed += counterHandler;

try
{
    Console.WriteLine("=== Створення замовлення ===");

    Order created = service.CreateOrder("C-101");

    Console.WriteLine($"Створено замовлення: {created.Id}");

    Console.WriteLine();

    Console.WriteLine("=== Додавання позицій ===");

    service.AddLine(
        created.Id,
        "P-101",
        "Кабель UTP cat6",
        50.00m,
        50);

    service.AddLine(
        created.Id,
        "P-102",
        "Конектор RJ-45",
        2.50m,
        20);

    Console.WriteLine();

    Console.WriteLine("=== Підтвердження замовлення ===");

    service.Confirm(created.Id);

    Console.WriteLine();

    Console.WriteLine($"Подій отримано: {changes}");

    Console.WriteLine();

    Console.WriteLine("=== Сценарій відмови ===");

    int changesBeforeError = changes;

    try
    {
        service.AddLine(
            created.Id,
            "P-103",
            "Миша",
            300.00m,
            1);
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"Помилка: {ex.GetType().Name} — {ex.Message}");
    }

    Console.WriteLine($"Подій до помилки: {changesBeforeError}");
    Console.WriteLine($"Подій після помилки: {changes}");

    Console.WriteLine();

    Console.WriteLine("=== Перевірка відписки ===");

    service.Changed -= OnOrderChanged;

    service.AddLine(
        silentOrder.Id,
        "P-104",
        "Клавіатура",
        800.00m,
        1);

    Console.WriteLine(
        $"Додано позицію до замовлення {silentOrder.Id}.");

    Console.WriteLine(
        $"Подій отримано після відписки: {changes}");

    Console.WriteLine();

    Console.WriteLine("=== Пошук замовлень ===");

    IReadOnlyList<Order> filtered = service.FindAll(
        order => order.Total < 100m);

    foreach (Order order in filtered)
    {
        Console.WriteLine(
            $"{order.Id} | {order.Total:F2} грн");
    }

    Console.WriteLine();

    Console.WriteLine("=== Завершення роботи ===");
}
finally
{
    service.Changed -= counterHandler;
}