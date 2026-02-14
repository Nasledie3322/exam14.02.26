using System.Net;
using Microsoft.EntityFrameworkCore;
using AutoMapper;

namespace Application.Services;

public class ProductService(IMapper mapper, ApplicationDbContext dbContext) : IProductService
{
    private readonly IMapper _mapper = mapper;
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task<Response<string>> Add(AddProductDto productDto)
    {
        try
        {
            var product = _mapper.Map<Product>(productDto);
            await _dbContext.Productes.AddAsync(product);
            await _dbContext.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Product dobavlen!");
        }
        catch (Exception ex)
        {
            return new Response<string>(HttpStatusCode.InternalServerError, ex.Message);
        }
    }

    public async Task<Response<string>> Update(long productId, UpdateProductDto productDto)
    {
        try
        {
            var product = await _dbContext.Productes.FindAsync(productId);
            if (product == null)
                return new Response<string>(HttpStatusCode.NotFound, "Product ne nayden!");

            _mapper.Map(productDto, product);
            await _dbContext.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Product obnovlen!");
        }
        catch (Exception ex)
        {
            return new Response<string>(HttpStatusCode.InternalServerError, ex.Message);
        }
    }

    public async Task<Response<string>> Delete(long productId)
    {
        try
        {
            var product = await _dbContext.Productes.FindAsync(productId);
            if (product == null)
                return new Response<string>(HttpStatusCode.NotFound, "Product ne nayden!");

            _dbContext.Productes.Remove(product);
            await _dbContext.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Product udaljon!");
        }
        catch (Exception ex)
        {
            return new Response<string>(HttpStatusCode.InternalServerError, ex.Message);
        }
    }

    public async Task<Response<List<Product>>> GetProducts()
    {
        try
        {
            var products = await _dbContext.Productes.ToListAsync();
            var response = new Response<List<Product>>(HttpStatusCode.OK, "Producty polucheny");
            response.Data = products;
            return response;
        }
        catch (Exception ex)
        {
            return new Response<List<Product>>(HttpStatusCode.InternalServerError, ex.Message);
        }
    }

    public async Task<Response<Product>> GetProductById(long productId)
    {
        try
        {
            var product = await _dbContext.Productes.FirstOrDefaultAsync(m => m.Id == productId);
            if (product == null)
                return new Response<Product>(HttpStatusCode.NotFound, "Product ne nayden!");

            return new Response<Product>(HttpStatusCode.OK, "Product poluchen", product);
        }
        catch (Exception ex)
        {
            return new Response<Product>(HttpStatusCode.InternalServerError, ex.Message);
        }
    }
}
