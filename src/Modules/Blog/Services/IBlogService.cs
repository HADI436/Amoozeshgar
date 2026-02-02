using AutoMapper;
using BlogModule.Domain;
using BlogModule.Ripositories.Categories;
using BlogModule.Ripositories.Posts;
using BlogModule.Services.DTOs.Command.Categories;
using BlogModule.Services.DTOs.Command.Posts;
using BlogModule.Services.DTOs.Quary;
using BlogModule.Utils;
using Common.Application;
using Common.Application.FileUtil.Interfaces;
using Common.Application.FileUtil.Services;
using Common.Application.SecurityUtil;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
namespace BlogModule.Services
{
    public interface IBlogService
    {
        Task<OperationResult> CreateCategory(CreateBlogCategoryCommand command);
        Task<OperationResult> EditCategory(EditCategoryCommand command);
        Task<OperationResult> DeleteCategory(Guid categoryId);
        Task<List<BlogCategoryDto>> GetAllCategories();
        Task<BlogCategoryDto> GetCategoryById(Guid Id);
        Task<OperationResult>CreatePost(CreatePostCommand command);
        Task<OperationResult>EditPost(EditPostCommand command);
        Task<OperationResult>DeletePost(Guid postId);
        Task<BlogPostDto?> GetPostById(Guid Id);

    }
    class BlogService : IBlogService
    {
        private readonly ICategoryRipository _CategoryRipository;
        private readonly IMapper _mapper;
        private readonly IPostRipository _postRipository;
        private readonly ILocalFileService _LocalFileService;
        public BlogService(ICategoryRipository categoryRipository, IPostRipository postRipository, IMapper mapper,ILocalFileService _LocalFileService)
        {
            _postRipository = postRipository;
            _CategoryRipository = categoryRipository;
            _mapper = mapper;

        }

        public async Task<OperationResult> CreateCategory(CreateBlogCategoryCommand command)
        {
            var Category = _mapper.Map<Category>(command);
            if (_CategoryRipository.Exists(f => f.Slug == Category.Slug))
                return OperationResult.Error("Slug Is Exist");
            _CategoryRipository.Add(Category);
            await _CategoryRipository.Save();
            return OperationResult.Success();
        }

        public async Task<OperationResult> CreatePost(CreatePostCommand command)
        {
            var post = _mapper.Map<Post>(command);
            if(await _postRipository.ExistsAsync(f=>f.Slug==command.Slug))
                return OperationResult.Error("Slug Is Exist");
            if (!command.ImageFile.IsImage())
                return OperationResult.Error("فایل نا معتبر است");
            var imagename = await _LocalFileService.SaveFileAndGenerateName(command.ImageFile, BlogDirectories.PostImage);
            post.ImageName = imagename;
            post.Visit = 1;
            post.Description= post.Description.SanitizeText();
            _postRipository.Add(post);
            await _postRipository.Save();
            return OperationResult.Success();
        }

        public async Task<OperationResult> DeleteCategory(Guid categoryId)
        {
            var category = await _CategoryRipository.GetAsync(categoryId);
            if (category == null)
                return OperationResult.NotFound();

            if (await _postRipository.ExistsAsync(f => f.CategoryId == categoryId))
                return OperationResult.Error("این دسته بندی قبلا استفاده شده است ، لطفا پست های مربوطه را حذف کنید و دوباره امتحان کنید");


            _CategoryRipository.Delete(category);
            await _CategoryRipository.Save();
            return OperationResult.Success();
        }

        public async Task<OperationResult> DeletePost(Guid postId)
        {
            var post = await _postRipository.GetAsync(postId);
            if (post == null) return OperationResult.NotFound();

            _postRipository.Delete(post);
            await _postRipository.Save();
            _LocalFileService.DeleteFile(BlogDirectories.PostImage, post.ImageName);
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

        public async Task<OperationResult> EditPost(EditPostCommand command)
        {
            var post = await _postRipository.GetAsync(command.Id);
            if (post == null) return OperationResult.NotFound();

            if (post.Slug != command.Slug)
                if (await _postRipository.ExistsAsync(f => f.Slug == command.Slug))
                    return OperationResult.Error("Slug is Exist");

            if (command.ImageFile != null)
                if (command.ImageFile.IsImage() == false)
                    return OperationResult.Error("عکس وارد شده نامعتبر است");
                else
                {
                    var imageName = await _LocalFileService.SaveFileAndGenerateName(command.ImageFile, BlogDirectories.PostImage);
                    post.ImageName = imageName;
                }
            post.Description = command.Description.SanitizeText();
            post.OwnerName = command.OwnerName;
            post.Title = command.Title;
            post.CategoryId = command.CategoryId;
            post.Slug = command.Slug;

            await _postRipository.Save();
            return OperationResult.Success();
        }



        public async Task<List<BlogCategoryDto>> GetAllCategories()
        {
            var categories = await _CategoryRipository.GetAll();

            return _mapper.Map<List<BlogCategoryDto>>(categories);
        }

        public async Task<BlogCategoryDto> GetCategoryById(Guid Id)
        {
            var category = await _CategoryRipository.GetAsync(Id);
            return _mapper.Map<BlogCategoryDto>(category);
        }

        public async Task<BlogPostDto?> GetPostById(Guid Id)
        {
            var post = await _postRipository.GetAsync(Id);
            if (post == null)
                return null;

            return _mapper.Map<BlogPostDto>(post);
        }
    }
}
