using BlogModule.Context;
using BlogModule.Domain;
using Common.Domain.Repository;
using Common.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
namespace BlogModule.Ripositories.Categories
{
    interface ICategoryRipository : IBaseRepository<Category>
    {
        void Delete(Category category);
        Task<List<Category>> GetAll();
    }
    class CategoryRipository : BaseRepository<Category, BlogContext>, ICategoryRipository
    {
        public CategoryRipository(BlogContext context) : base(context)
        {
        }

        public void Delete(Category category)
        {
            Context.Categories.Remove(category);
        }

        public async Task<List<Category>> GetAll()
        {
            return await Context.Categories.ToListAsync();
        }
    }
}
