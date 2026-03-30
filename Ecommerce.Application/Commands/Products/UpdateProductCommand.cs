using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Commands.Products
{
    public record UpdateProductCommand
        (
        int Id,
        string Name,
        string Description,
        decimal Price
        ) : IRequest<bool>;
  
}
