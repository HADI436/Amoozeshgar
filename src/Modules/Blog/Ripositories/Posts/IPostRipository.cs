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
        void Delete(Post post);
        Task GetTracking(Guid id);
    }
    class PostRipository : BaseRepository<Post, BlogContext>, IPostRipository
    {
        public PostRipository(BlogContext context) : base(context)
        {
        }

        public void Delete(Post post)
        {
            Context.Posts.Remove(post);
        }

        public Task GetTracking(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
