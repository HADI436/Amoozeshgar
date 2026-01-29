using BlogModule.Domain;
using Common.Domain.Repository;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Common.Infrastructure.Repository;
using BlogModule.Context;

namespace BlogModule.Ripositories.Categories
{
    interface ICategoryRipository : IBaseRepository<Category>
    {
        Task<Category> GetAsync(Guid id);
    }
    class CategoryRipository : BaseRepository<Category, BlogContext>, ICategoryRipository
    {
        public CategoryRipository(BlogContext context) : base(context)
        {
        }
    }
}
