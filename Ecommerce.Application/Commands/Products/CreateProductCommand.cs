using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace Ecommerce.Application.Commands.Products
{
    public record CreateProductCommand
    (
      string Name,
      string Description,
      decimal Price

    ) : IRequest<int>;
}
