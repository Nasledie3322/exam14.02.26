using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Entities;
using WebApi.Interfaces;
using WebApi.Responce;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    private readonly ICategoryService _categoryService = categoryService;

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<Response<List<Category>>>> GetAll()
    {
        var result = await _categoryService.GetCategorys();
        return StatusCode((int)result.StatusCode, result);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<Response<Category>>> GetById(long id)
    {
        var result = await _categoryService.GetCategoryById(id);
        return StatusCode((int)result.StatusCode, result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<Response<string>>> Create([FromBody] AddCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new Response<string>(HttpStatusCode.BadRequest, "Invalid input"));

        var result = await _categoryService.Add(dto);
        return StatusCode((int)result.StatusCode, result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Response<string>>> Update(long id, [FromBody] UpdateCategoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new Response<string>(HttpStatusCode.BadRequest, "Invalid input"));

        var result = await _categoryService.Update(id, dto);
        return StatusCode((int)result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Response<string>>> Delete(long id)
    {
        var result = await _categoryService.Delete(id);
        return StatusCode((int)result.StatusCode, result);
    }
}
