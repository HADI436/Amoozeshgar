using System;
using System.Collections.Generic;
using System.Text;

namespace BlogModule.Services.DTOs.Quary
{
   public class BlogCategoryDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Slug { get; set; }
    }
}
