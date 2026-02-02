using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlogModule.Services.DTOs.Command.Posts
{
    public class CreatePostCommand
    {

        public string Title { get; set; }
        public Guid UserId { get; set; }
        public string OwnerName { get; set; }
        public string Description { get; set; }
        public string Slug { get; set; }
        public IFormFile ImageFile { get; set; }
        public Guid CategoryId { get; set; }
        public Guid Id { get; internal set; }
    }
}

