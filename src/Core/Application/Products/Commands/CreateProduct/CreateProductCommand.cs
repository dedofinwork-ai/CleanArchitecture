using MediatR;
using Application.Products.DTOs;

namespace Application.Products.Commands.CreateProduct;

/// <summary>
/// Command to create a new product
/// </summary>
public class CreateProductCommand : IRequest<ProductDto>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
}
