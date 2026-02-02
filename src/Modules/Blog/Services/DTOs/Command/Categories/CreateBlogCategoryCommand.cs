using BlogModule.Domain;
using Microsoft.AspNetCore.Http;
namespace BlogModule.Services.DTOs.Command.Categories
{
    public class CreateBlogCategoryCommand
    {
        public string Title { get; set; }
        public string Slug { get; set; }
    }
}
