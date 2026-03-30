using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

using Ecommerce.Domain.Entities;
namespace Ecommerce.Application.Queries
{
    public record GetProductByIdQuery(int Id) : IRequest<Product>;

}
