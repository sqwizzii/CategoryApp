using System.ComponentModel.DataAnnotations;

namespace CategoryCRUD.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Назва обов’язкова")]
        public string Name { get; set; } = string.Empty;

        public string? ImagePath { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}
