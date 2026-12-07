using System.Collections.Generic;
using Core.Domain;

namespace Core;

public static class SampleData
{
    public static IReadOnlyList<Order> Orders()
    {
        
        (string Id, string CustomerId, string ProductId, string Name,
            decimal Price, int Quantity, bool IsConfirmed)[] data =
        [
            ("O-001", "C-001", "P-001", "Підставка для ноутбука", 450m, 1, true),
            ("O-002", "C-002", "P-002", "Кабель USB-C", 50m, 2, true),
            ("O-003", "C-001", "P-003", "Комп'ютерна миша", 300m, 1, true),
            ("O-004", "C-003", "P-004", "Клавіатура", 800m, 1, true),
            ("O-005", "C-002", "P-005", "USB-накопичувач", 120m, 2, false),
            ("O-006", "C-004", "P-006", "Монітор", 4200m, 1, true),
            ("O-007", "C-003", "P-007", "Навушники", 650m, 1, true),
            ("O-008", "C-001", "P-008", "Килимок для миші", 150m, 2, false),
            ("O-009", "C-005", "P-009", "Кабель HDMI", 50m, 1, true),
            ("O-010", "C-004", "P-010", "Мережевий адаптер", 250m, 2, true),
            ("O-011", "C-002", "P-011", "USB-концентратор", 900m, 1, true),
            ("O-012", "C-005", "P-012", "Зовнішній SSD", 1800m, 1, true),
            ("O-013", "C-003", "P-013", "Комп'ютерна миша", 300m, 2, false),
            ("O-014", "C-001", "P-014", "Клавіатура", 800m, 1, true),
            ("O-015", "C-004", "P-015", "Вебкамера", 1200m, 1, true),
            ("O-016", "C-002", "P-016", "Кабель USB-C", 50m, 1, false),
            ("O-017", "C-005", "P-017", "Навушники", 650m, 2, true),
            ("O-018", "C-003", "P-018", "Підставка для ноутбука", 450m, 1, true)
        ];

        List<Order> orders = [];

        foreach (var item in data)
        {
            Order order = Order.Create(item.Id, item.CustomerId);

            order.AddLine(
                item.ProductId,
                item.Name,
                item.Price,
                item.Quantity);

            if (item.IsConfirmed)
                order.Confirm();

            orders.Add(order);
        }

        return orders;
    }
}