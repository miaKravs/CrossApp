
using System;
using System.IO;
using System.Linq;
using Core;
using Core.Abstractions;
using Core.Services;
using Core.Storage;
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

Console.WriteLine($"Сховище: {store.GetType().Name}");

Console.WriteLine();

try
{
    Console.WriteLine("=== Створення замовлення ===");

    Order created = service.CreateOrder("C-101");

    Console.WriteLine($"Створено замовлення: {created.Id}");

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

    Console.WriteLine("До замовлення додано дві позиції.");

    service.Confirm(created.Id);

    Console.WriteLine("Замовлення підтверджено.");

    Console.WriteLine();

    Console.WriteLine("=== Список замовлень ===");

    foreach (Order order in service.All())
    {
        Console.WriteLine(
            $" {order.Id} | {order.CustomerId} | " +
            $"{order.Total:F2} грн | " +
            $"Підтверджено: {order.IsConfirmed}");
    }

    Console.WriteLine();

    Console.WriteLine("=== Пошук замовлення ===");

    Order? found = service.Find(created.Id);

    if (found is not null)
        Console.WriteLine(found);
    else
        Console.WriteLine("Замовлення не знайдено.");

    Console.WriteLine();

    Console.WriteLine("=== Сценарій відмови ===");

    TryDo(
        "додавання дубліката замовлення",
        () => store.Add(created));

    TryDo(
        "пошук неіснуючого замовлення",
        () => service.Confirm("NOT-FOUND"));

    Console.WriteLine();

    Console.WriteLine("=== Завершення роботи ===");
}
catch (Exception ex)
{
    Console.WriteLine($"Помилка: {ex.Message}");
}

static void TryDo(string title, Action action)
{
    try
    {
        action();

        Console.WriteLine(
            $"{title}: операція виконана.");
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $"{title}: {ex.GetType().Name} — {ex.Message}");
    }
}