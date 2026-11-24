using System.Collections.Generic;
using Core.Domain;

namespace Core;

public static class SampleData
{
    public static IReadOnlyList<Order> Orders()
    {
        string[] names =
        [
            "Кава арабіка",
            "Чай чорний",
            "Цукор",
            "Молоко",
            "Печиво",
            "Шоколад",
            "Борошно",
            "Рис",
            "Макарони",
            "Олія",
            "Сік",
            "Вода",
            "Крупа",
            "Сир",
            "Масло"
        ];

        decimal[] prices =
        [
            12.50m, 8.20m, 2.10m, 3.40m, 4.75m,
            5.60m, 6.30m, 7.20m, 8.50m, 9.40m,
            4.20m, 1.50m, 3.80m, 11.20m, 10.50m
        ];

        List<Order> orders = [];

        for (int i = 0; i < names.Length; i++)
        {
            Order order = Order.Create(
                $"O-{i + 1:000}",
                $"C-{i + 1:000}");

            order.AddLine(
                $"P-{i + 1:000}",
                names[i],
                prices[i],
                i + 1);

            order.Confirm();

            orders.Add(order);
        }

        return orders;
    }
}