using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Dto;

public record OrderLineDto(
    string ProductId,
    string Name,
    decimal Price,
    int Quantity);