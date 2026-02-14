using WebApi.DTOs;
using WebApi.Entities;
using WebApi.Responce;

namespace WebApi.Interfaces;

public interface ICategoryService
{
    Task<Response<string>> Add(AddCategoryDto categoryDto);
    Task<Response<string>> Update(long categoryId, UpdateCategoryDto categoryDto);
    Task<Response<string>> Delete(long categoryId);
    Task<Response<List<Category>>> GetCategorys();
    Task<Response<Category>> GetCategoryById(long categoryId);
}
