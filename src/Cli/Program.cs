
using Core.Dto;
using System.Text;
using Core.Domain;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== Сценарій 1: успіх ===");

Order order = Order.Create("C-001");

order.AddLine("P-001", "Кава арабіка", 12.50m, 2);
order.AddLine("P-002", "Чай чорний", 8.20m, 1);

Console.WriteLine(order);

Console.WriteLine("Рядки замовлення:");

foreach (OrderLine line in order.Lines)
{
    Console.WriteLine($" {line}");
}

Console.WriteLine($"Загальна сума: {order.Total:F2} грн");

order.Confirm();

Console.WriteLine($"Замовлення підтверджено: {order.IsConfirmed}");

Console.WriteLine();
Console.WriteLine("=== Перевірка ToDto / FromDto ===");

OrderDto dto = order.ToDto();
Order restoredOrder = Order.FromDto(dto);

Console.WriteLine("Відновлене замовлення:");
Console.WriteLine(restoredOrder);

Console.WriteLine();
Console.WriteLine("=== Сценарій 2: порушення інваріантів ===");

Order draftOrder = Order.Create("C-002");

TryDo(
    "порожній ідентифікатор клієнта",
    () => Order.Create(" "));

TryDo(
    "нульова кількість товару",
    () => draftOrder.AddLine("P-003", "Цукор", 2.10m, 0));

TryDo(
    "від'ємна ціна товару",
    () => draftOrder.AddLine("P-004", "Молоко", -3.40m, 1));

TryDo(
    "підтвердження порожнього замовлення",
    () => draftOrder.Confirm());

draftOrder.AddLine("P-005", "Печиво", 4.75m, 2);
draftOrder.Confirm();

TryDo(
    "додавання рядка до підтвердженого замовлення",
    () => draftOrder.AddLine("P-006", "Шоколад", 5.60m, 1));

Console.WriteLine();
Console.WriteLine("Стан замовлення після перевірок:");
Console.WriteLine(draftOrder);

static void TryDo(string title, Action action)
{
    try
    {
        action();

        Console.WriteLine(
            $" {title}: виняток НЕ спрацював — інваріант відсутній!");
    }
    catch (Exception ex)
    {
        Console.WriteLine(
            $" {title}: {ex.GetType().Name} — {ex.Message}");
    }
}