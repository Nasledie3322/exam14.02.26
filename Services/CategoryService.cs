using System.Net;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using WebApi.Interfaces;
using WebApi.Data;
using WebApi.Responce;
using WebApi.DTOs;
using WebApi.Entities;

namespace WebApi.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IMapper _mapper;

    public CategoryService(ApplicationDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<Response<string>> Add(AddCategoryDto categoryDto)
    {
        try
        {
            var category = _mapper.Map<Category>(categoryDto);
            await _dbContext.Categories.AddAsync(category);
            await _dbContext.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Category added successfully");
        }
        catch (Exception ex)
        {
            return new Response<string>(HttpStatusCode.InternalServerError, ex.Message);
        }
    }

    public async Task<Response<string>> Update(long categoryId, UpdateCategoryDto categoryDto)
    {
        try
        {
            var category = await _dbContext.Categories.FindAsync(categoryId);
            if (category == null)
                return new Response<string>(HttpStatusCode.NotFound, "Category not found");

            _mapper.Map(categoryDto, category);
            await _dbContext.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Category updated successfully");
        }
        catch (Exception ex)
        {
            return new Response<string>(HttpStatusCode.InternalServerError, ex.Message);
        }
    }

    public async Task<Response<string>> Delete(long categoryId)
    {
        try
        {
            var category = await _dbContext.Categories.FindAsync(categoryId);
            if (category == null)
                return new Response<string>(HttpStatusCode.NotFound, "Category not found");

            _dbContext.Categories.Remove(category);
            await _dbContext.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Category deleted successfully");
        }
        catch (Exception ex)
        {
            return new Response<string>(HttpStatusCode.InternalServerError, ex.Message);
        }
    }

    public async Task<Response<List<Category>>> GetCategorys()
    {
        try
        {
            var categories = await _dbContext.Categories.Include(c => c.Products).ToListAsync();
            return new Response<List<Category>>(HttpStatusCode.OK, "Categories retrieved", categories);
        }
        catch (Exception ex)
        {
            return new Response<List<Category>>(HttpStatusCode.InternalServerError, ex.Message);
        }
    }

    public async Task<Response<Category>> GetCategoryById(long categoryId)
    {
        try
        {
            var category = await _dbContext.Categories.FindAsync(categoryId);
            if (category == null)
                return new Response<Category>(HttpStatusCode.NotFound, "Category not found");

            return new Response<Category>(HttpStatusCode.OK, "Category retrieved", category);
        }
        catch (Exception ex)
        {
            return new Response<Category>(HttpStatusCode.InternalServerError, ex.Message);
        }
    }
}
