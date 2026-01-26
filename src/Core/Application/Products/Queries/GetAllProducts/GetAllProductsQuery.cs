using MediatR;
using Application.Products.DTOs;

namespace Application.Products.Queries.GetAllProducts;

/// <summary>
/// Query to get all products with pagination
/// </summary>
public class GetAllProductsQuery : IRequest<PaginatedResult<ProductDto>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
