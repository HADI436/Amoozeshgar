using BlogModule.Domain;
using Microsoft.AspNetCore.Http;
namespace BlogModule.Services.DTOs.Command.Categories
{
    public class EditCategoryCommand
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Slug { get; set; }
    }
}

