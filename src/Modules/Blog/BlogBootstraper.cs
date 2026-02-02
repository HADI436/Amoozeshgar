using AutoMapper;
using BlogModule.Context;
using BlogModule.Ripositories.Categories;
using BlogModule.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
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
            services.AddScoped<ICategoryRipository, CategoryRipository>();
            services.AddAutoMapper(cfg => {
                cfg.AddProfile<MapperProfile>();
            }, Assembly.GetExecutingAssembly());
            return services;
        }
    }
}
