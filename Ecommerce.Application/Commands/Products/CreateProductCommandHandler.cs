using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Interfaces.Products;

namespace Ecommerce.Application.Commands.Products
    
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    private readonly IProductRepository _repository;
    public CreateProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }
    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price
        };
        await _repository.AddProductasync(product);
        return product.Id;
    }

}
}
