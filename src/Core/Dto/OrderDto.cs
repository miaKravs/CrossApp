using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Dto;

public record OrderDto(
    string CustomerId,
    IReadOnlyList<OrderLineDto> Lines,
    bool IsConfirmed);