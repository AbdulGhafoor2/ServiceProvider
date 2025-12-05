using ServiceProvider.Entities;
using ServiceProvider.Interfaces;
using static ServiceProvider.DTO.CategoryDtos;

namespace ServiceProvider.Services
{
    public class CategoryService
    {
        private readonly ICategoryRepository _repo;
        public CategoryService(ICategoryRepository repo) => _repo = repo;

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var cats = await _repo.GetAllAsync();
            return cats.Select(c => new CategoryDto(c.Id, c.Name, c.Description));
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
        {
            var entity = new Category { Name = dto.Name, Description = dto.Description };
            await _repo.AddAsync(entity);
            return new CategoryDto(entity.Id, entity.Name, entity.Description);
        }

        public async Task UpdateAsync(int id, UpdateCategoryDto dto)
        {
            var ex = await _repo.GetAsync(id) ?? throw new Exception("Not found");
            ex.Name = dto.Name;
            ex.Description = dto.Description;
            await _repo.UpdateAsync(ex);
        }
    }
}
