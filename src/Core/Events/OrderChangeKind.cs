using System;

namespace Core.Events;

public enum OrderChangeKind
{
    OrderCreated,
    LineAdded,
    OrderConfirmed
}
