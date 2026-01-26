using MediatR;
using AutoMapper;
using Domain.Repositories;
using Application.Products.DTOs;

namespace Application.Products.Queries.GetAllProducts;

/// <summary>
/// Handler for GetAllProductsQuery
/// </summary>
public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, PaginatedResult<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetAllProductsQueryHandler(
        IProductRepository productRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<PaginatedResult<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var skip = (request.Page - 1) * request.PageSize;
        var products = await _productRepository.GetAllAsync(skip, request.PageSize, cancellationToken);
        var totalCount = await _productRepository.GetCountAsync(cancellationToken);

        return new PaginatedResult<ProductDto>
        {
            Items = _mapper.Map<List<ProductDto>>(products),
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }
}
