using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces.Products;

namespace Ecommerce.Application.Queries
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Product?>
    {
       private readonly IProductRepository  _repository;    
        public GetProductByIdQueryHandler(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<Product?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetProductByIdAsync(request.Id);
        }
    }
}
