using MediatR;
using Application.Products.DTOs;

namespace Application.Products.Queries.GetProductById;

/// <summary>
/// Query to get a product by id
/// </summary>
public class GetProductByIdQuery : IRequest<ProductDto?>
{
    public Guid Id { get; set; }
}
