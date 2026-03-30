using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Commands.Products
{
    public record DeleteProductCommand(int Id) : IRequest<bool>;
   
}
