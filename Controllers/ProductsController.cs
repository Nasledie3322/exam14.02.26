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
public class ProductsController(IProductService productService) : ControllerBase
{
    private readonly IProductService _productService = productService;

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<Response<List<Product>>>> GetAll()
    {
        var result = await _productService.GetProducts();
        return StatusCode((int)result.StatusCode, result);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<Response<Product>>> GetById(long id)
    {
        var result = await _productService.GetProductById(id);
        return StatusCode((int)result.StatusCode, result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<Response<string>>> Create([FromBody] AddProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new Response<string>(HttpStatusCode.BadRequest, "Invalid input"));

        var result = await _productService.Add(dto);
        return StatusCode((int)result.StatusCode, result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Response<string>>> Update(long id, [FromBody] UpdateProductDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new Response<string>(HttpStatusCode.BadRequest, "Invalid input"));

        var result = await _productService.Update(id, dto);
        return StatusCode((int)result.StatusCode, result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Response<string>>> Delete(long id)
    {
        var result = await _productService.Delete(id);
        return StatusCode((int)result.StatusCode, result);
    }
}
