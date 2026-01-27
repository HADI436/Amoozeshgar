using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlogModule.Context;
using BlogModule.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BlogModule
{
    public static class BlogBootstraper
    {
        public static IServiceCollection InitBlogModule(this IServiceCollection services,IConfiguration config)
        {
            services.AddDbContext<BlogContext>(option =>
            {
                option.UseSqlServer(config.GetConnectionString("Blog_Context"));
            });
            services.AddScoped<IBlogService, BlogService>();
            return services;
        }
    }
}
