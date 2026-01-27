using BlogModule.Context;
using BlogModule.Domain;
using Common.Domain.Repository;
using Common.Infrastructure.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlogModule.Ripositories.Posts
{
    interface IPostRipository : IBaseRepository<Post>
    {
    }
    class PostRipository : BaseRepository<Post, BlogContext>, IPostRipository
    {
        public PostRipository(BlogContext context) : base(context)
        {
        }
    }
}
