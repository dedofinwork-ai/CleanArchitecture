using MediatR;
using AutoMapper;
using Domain.Repositories;
using Application.Products.DTOs;

namespace Application.Products.Queries.GetProductsByPriceRange;

/// <summary>
/// Handler for GetProductsByPriceRangeQuery
/// </summary>
public class GetProductsByPriceRangeQueryHandler : IRequestHandler<GetProductsByPriceRangeQuery, List<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductsByPriceRangeQueryHandler(
        IProductRepository productRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<List<ProductDto>> Handle(GetProductsByPriceRangeQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetByPriceRangeAsync(
            request.MinPrice,
            request.MaxPrice,
            cancellationToken);

        return _mapper.Map<List<ProductDto>>(products);
    }
}
