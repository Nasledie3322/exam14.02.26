public interface IProductService
{
    Task<Response<string>> Add(AddProductDto productDto);
    Task<Response<string>> Update(long productId, UpdateProductDto productDto);
    Task<Response<string>> Delete(long productId);
    Task<Response<List<Product>>> GetProducts();
    Task<Response<Product>> GetProductById(long productId);
}