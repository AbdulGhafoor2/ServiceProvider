using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceProvider.Services;
using static ServiceProvider.DTO.CategoryDtos;

namespace ServiceProvider.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatogaryController : ControllerBase
    {
        private readonly CategoryService _service;
        public CatogaryController(CategoryService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.GetAllAsync());

        [HttpPost]
        // [Authorize(Roles = "Admin")] // optional
        public async Task<IActionResult> Create(CreateCategoryDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        // [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, UpdateCategoryDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }
    }
}
