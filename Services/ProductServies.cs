using System.Net;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using WebApi.Data;
using WebApi.DTOs;
using WebApi.Entities;
using WebApi.Interfaces;
using WebApi.Responce;

namespace WebApi.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IMapper _mapper;

    public ProductService(ApplicationDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<Response<string>> Add(AddProductDto productDto)
    {
        try
        {
            var product = _mapper.Map<Product>(productDto);
            await _dbContext.Productes.AddAsync(product);
            await _dbContext.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Product added successfully");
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
                return new Response<string>(HttpStatusCode.NotFound, "Product not found");

            _mapper.Map(productDto, product);
            await _dbContext.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Product updated successfully");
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
                return new Response<string>(HttpStatusCode.NotFound, "Product not found");

            _dbContext.Productes.Remove(product);
            await _dbContext.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Product deleted successfully");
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
            var products = await _dbContext.Productes.Include(p => p.Category).ToListAsync();
            return new Response<List<Product>>(HttpStatusCode.OK, "Products retrieved", products);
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
            var product = await _dbContext.Productes.FindAsync(productId);
            if (product == null)
                return new Response<Product>(HttpStatusCode.NotFound, "Product not found");

            return new Response<Product>(HttpStatusCode.OK, "Product retrieved", product);
        }
        catch (Exception ex)
        {
            return new Response<Product>(HttpStatusCode.InternalServerError, ex.Message);
        }
    }
}
