using BlogModule.Domain;
using BlogModule.Ripositories.Categories;
using BlogModule.Services.DTOs.Command;
using BlogModule.Services.DTOs.Quary;
using BlogModule.Utilites;
using Common.Application;

namespace BlogModule.Services
{
    public interface IBlogService
    {
        Task<OperationResult> CreateCategory(CreateCategoryCommand command);
        Task<OperationResult> EditCategory(EditCategoryCommand command);
        Task<OperationResult> DeleteCategory(Guid Id);
        Task<List<BlogCategoryDto>> GetAllCategories();
        Task<BlogCategoryDto> GetCategoryById(Guid Id);

    }
    class BlogService : IBlogService
    {
        private readonly ICategoryRipository _CategoryRipository;
        private readonly IMapper _mapper;
        public BlogService(ICategoryRipository categoryRipository, IMapper mapper)
        {
            _CategoryRipository = categoryRipository;
            _mapper = mapper;

        }

        public async Task<OperationResult> CreateCategory(CreateCategoryCommand command)
        {
            var Category = _mapper.Map<Category>(command);
            if (_CategoryRipository.Exists(f => f.Slug == Category.Slug))
                return OperationResult.Error("Slug Is Exist");
            _CategoryRipository.Add(Category);
            await _CategoryRipository.Save();
            return OperationResult.Success();
        }

        public async Task<OperationResult> DeleteCategory(Guid Id)
        {
            throw new NotImplementedException();
        }

        public async Task<OperationResult> EditCategory(EditCategoryCommand command)
        {
            var Category = _CategoryRipository.GetAsync(command.id)
            if (_CategoryRipository.Exists(f => f.Slug == Category.Slug))
                return OperationResult.Error("Slug Is Exist");
            _CategoryRipository.Add(Category);
            await _CategoryRipository.Save();
            return OperationResult.Success();
        }

        public async Task<List<BlogCategoryDto>> GetAllCategories()
        {
            throw new NotImplementedException();
        }

        public async Task<BlogCategoryDto> GetCategoryById(Guid Id)
        {
            throw new NotImplementedException();
        }
    }
}
