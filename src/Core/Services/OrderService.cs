using System;
using System.Collections.Generic;
using Core.Abstractions;
using Core.Domain;

namespace Core.Services;

public sealed class OrderService
{
    private readonly IOrderStore _store;

    public OrderService(IOrderStore store)
    {
        _store = store ??
            throw new ArgumentNullException(nameof(store));
    }

    public Order CreateOrder(string customerId)
    {
        string id = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        Order order = Order.Create(id, customerId);

        _store.Add(order);

        return order;
    }

    public Order AddLine(
        string id,
        string productId,
        string name,
        decimal price,
        int quantity)
    {
        Order order = _store.GetById(id)
            ?? throw new InvalidOperationException(
                $"Замовлення з id={id} не знайдено.");

        order.AddLine(productId, name, price, quantity);

        _store.Update(order);

        return order;
    }

    public Order Confirm(string id)
    {
        Order order = _store.GetById(id)
            ?? throw new InvalidOperationException(
                $"Замовлення з id={id} не знайдено.");

        order.Confirm();

        _store.Update(order);

        return order;
    }

    public IReadOnlyList<Order> All() =>
        _store.List();

    public Order? Find(string id) =>
        _store.GetById(id);
}
