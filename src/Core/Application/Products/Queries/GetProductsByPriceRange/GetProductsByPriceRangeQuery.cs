using MediatR;
using Application.Products.DTOs;

namespace Application.Products.Queries.GetProductsByPriceRange;

/// <summary>
/// Query to get products by price range
/// </summary>
public class GetProductsByPriceRangeQuery : IRequest<List<ProductDto>>
{
    public decimal MinPrice { get; set; }
    public decimal MaxPrice { get; set; }
}
