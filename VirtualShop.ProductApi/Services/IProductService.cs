using VirtualShop.ProductApi.DTOs;

namespace VirtualShop.ProductApi.Services;

public interface IProductService
{
    Task<IEnumerable<ProductDTO>> GetProducts();
    Task<ProductDTO> GetProductById(int id);
    Task CreateProduct(ProductDTO productDTO);
    Task UpdateProduct(ProductDTO productDTO);
    Task DeleteProduct(int id);
}
