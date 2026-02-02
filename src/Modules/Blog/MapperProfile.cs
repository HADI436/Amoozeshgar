using AutoMapper;
using BlogModule.Domain;
using BlogModule.Services.DTOs.Command.Categories;
using BlogModule.Services.DTOs.Command.Posts;
using BlogModule.Services.DTOs.Quary;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace BlogModule
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<Category, BlogCategoryDto>().ReverseMap();
            CreateMap<Category, CreateBlogCategoryCommand>().ReverseMap();


            CreateMap<Post, CreatePostCommand>().ReverseMap();
            CreateMap<Post, BlogPostDto>().ReverseMap();
        }
    }
}
