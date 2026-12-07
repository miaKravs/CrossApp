using System;
using System.Collections.Generic;
using Core.Abstractions;
using Core.Domain;
using Core.Events;
using System.Linq;

namespace Core.Services;

public sealed class OrderService
{
    private readonly IOrderStore _store;

    public event EventHandler<OrderChangedEventArgs>? Changed;

    public OrderService(IOrderStore store)
    {
        _store = store ??
            throw new ArgumentNullException(nameof(store));
    }

    private void OnChanged(Order order, OrderChangeKind kind) =>
        Changed?.Invoke(
            this,
            new OrderChangedEventArgs(
                order.Id,
                kind,
                order.Lines.Count,
                order.Total));

    public Order CreateOrder(string customerId)
    {
        string id = Guid.NewGuid()
            .ToString("N")[..8]
            .ToUpperInvariant();

        Order order = Order.Create(id, customerId);

        _store.Add(order);

        OnChanged(order, OrderChangeKind.OrderCreated);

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

        OnChanged(order, OrderChangeKind.LineAdded);

        return order;
    }

    public Order Confirm(string id)
    {
        Order order = _store.GetById(id)
            ?? throw new InvalidOperationException(
                $"Замовлення з id={id} не знайдено.");

        order.Confirm();

        _store.Update(order);

        OnChanged(order, OrderChangeKind.OrderConfirmed);

        return order;
    }

    public IReadOnlyList<Order> All() =>
        _store.List();

    public Order? Find(string id) =>
        _store.GetById(id);

    public IReadOnlyList<Order> FindAll(
        Func<Order, bool> predicate) =>
        _store.List().Where(predicate).ToList();
}
