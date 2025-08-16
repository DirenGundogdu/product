using System;
using Product.Application.DTOs;

namespace Product.Infrastructure.Services;

public interface IProductService
{
    Task Create(ProductDTO entity);
    Task<IEnumerable<ProductDTO>> GetAll(int pageNumber);
    Task<ProductDTO> GetById(int id);
    Task<string> GetProductUrl(int productId);
    Task Update(ProductDTO entity);
    Task Delete(int id); 
}
