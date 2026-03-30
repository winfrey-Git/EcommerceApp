using Ecommerce.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Queries
{
    public record GetProductsQuery() : IRequest<IEnumerable<Product>>;
    
}
