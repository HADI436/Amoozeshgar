using BlogModule.Domain;
using BlogModule.Ripositories.Categories;
using BlogModule.Ripositories.Posts;
using BlogModule.Services.DTOs.Command;
using BlogModule.Services.DTOs.Quary;
using BlogModule.Utilites;
using Common.Application;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace BlogModule.Services
{
    public interface IBlogService
    {
        Task<OperationResult> CreateCategory(CreateCategoryCommand command);
        Task<OperationResult> EditCategory(EditCategoryCommand command);
        Task<OperationResult> DeleteCategory(Guid CategoryId);
        Task<List<BlogCategoryDto>> GetAllCategories();
        Task<BlogCategoryDto> GetCategoryById(Guid Id);

    }
    class BlogService : IBlogService
    {
        private readonly ICategoryRipository _CategoryRipository;
        private readonly IMapper _mapper;
        private readonly IPostRipository _postRipository;
        
        public BlogService(ICategoryRipository categoryRipository, IPostRipository postRipository, IMapper mapper)
        {
            _postRipository = postRipository;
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

        public async Task<OperationResult> DeleteCategory(Guid CategoryId)
        {
            var category = await _CategoryRipository.GetAsync(CategoryId);
            if (category == null)
                return OperationResult.NotFound();

            if (await _postRipository.ExistsAsync(f => f.CategoryId == CategoryId))
                return OperationResult.Error("این دسته بندی قبلا استفاده شده است ، لطفا پست های مربوطه را حذف کنید و دوباره امتحان کنید");


            _CategoryRipository.Delete(category);
            await _CategoryRipository.Save();
            return OperationResult.Success();
        }

        public async Task<OperationResult> EditCategory(EditCategoryCommand command)
        {
            var category = await _CategoryRipository.GetAsync(command.Id);
            if (category == null)
                return OperationResult.NotFound();
            if (command.Slug != category.Slug)
            {
               if(await _CategoryRipository.ExistsAsync(f => f.Slug == category.Slug))
                { 
                    return OperationResult.Error("Slug Is Exist");
                }
            }
            category.Slug= command.Slug;
            category.Title= command.Title;
            _CategoryRipository.Update(category);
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
