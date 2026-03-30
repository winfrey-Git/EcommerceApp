using Ecommerce.Domain.Interfaces.Products;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Commands.Products
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly IProductRepository _repository;
        public DeleteProductCommandHandler(IProductRepository reporitory)
        {
                       _repository = reporitory;

        }

        public async Task<bool> Handle(DeleteProductCommand request , CancellationToken cancellationToken)
        {
            var product = await _repository.GetProductByIdAsync(request.Id);
            if (product == null)
                return false;

            await _repository.DeleteProductAsync(request.Id);
            return true;
        }
    }
}
