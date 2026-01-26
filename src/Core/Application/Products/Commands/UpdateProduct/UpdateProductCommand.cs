using MediatR;

namespace Application.Products.Commands.UpdateProduct;

/// <summary>
/// Command to update a product
/// </summary>
public class UpdateProductCommand : IRequest<Unit>
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public int? Stock { get; set; }
}
