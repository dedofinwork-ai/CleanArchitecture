using MediatR;

namespace Application.Products.Commands.DeleteProduct;

/// <summary>
/// Command to delete a product
/// </summary>
public class DeleteProductCommand : IRequest<Unit>
{
    public Guid Id { get; set; }
}
