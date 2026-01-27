using System;
using System.Collections.Generic;
using System.Text;
namespace BlogModule.Services.DTOs.Command
{
    public class EditCategoryCommand
    {
        public Guid Id { get; set; }
        public Guid CategoryId { get; set; }
        public string Title { get; set; }
        public string OwnerName { get; set; }
        public string Description { get; set; }
        public string Slug { get; set; }
    }
}
