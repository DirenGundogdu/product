using System;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Product.Application.DTOs;
using Product.Application.Repositories;

namespace Product.Infrastructure.Services;

public class ProductService: IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;
    private readonly IHttpContextAccessor _httpContextAccessor;
    public ProductService(IProductRepository productRepository, IMapper mapper, IHttpContextAccessor httpContextAccessor)
    {
        _productRepository = productRepository;
        _mapper = mapper;
        _httpContextAccessor = httpContextAccessor;
    }
    public Task Create(ProductDTO productDTO)
    {
        var product = _mapper.Map<Domain.Entities.Product>(productDTO);
        _productRepository.Create(product);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<ProductDTO>> GetAll(int pageNumber)
    {
        var products = await _productRepository.GetAll(pageNumber);
        var productDTOs = _mapper.Map<IEnumerable<ProductDTO>>(products);
        return productDTOs;
    }

    public async Task<ProductDTO> GetById(int id)
    {
        var product = await _productRepository.GetById(id);
        return _mapper.Map<ProductDTO>(product);
    }

    public async Task<string> GetProductUrl(int productId)
    {
        var product = await _productRepository.GetById(productId);
        var request = _httpContextAccessor.HttpContext?.Request;
        var baseUrl = $"{request?.Scheme}://{request?.Host}";
        return $"{baseUrl}/{product.Name}-{product.Id}";
    }

    public async Task Update(ProductDTO entity)
    {
        var product = _mapper.Map<Domain.Entities.Product>(entity);
        await _productRepository.Update(product);
    }

    public async Task Delete(int id)
    {
        var product = await _productRepository.GetById(id);
       await _productRepository.Delete(product);
    }
}
