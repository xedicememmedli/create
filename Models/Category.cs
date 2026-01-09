using front_to_back_code.Controllers;
using front_to_back_code.Models.Base;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace front_to_back_code.Models
{
    public class Category : BaseEntity
    {
        [MaxLength(30, ErrorMessage = "Name 30 dan cox yazmaq olmaz")]
       
      
        public string Title { get; set; }
        public string Image { get; set; } = string.Empty;

        public List<Product> Products { get; set; } = new List<Product>();

        //[NotMapped]
        //public IFormFile? Photo { get; set; }
    }
}