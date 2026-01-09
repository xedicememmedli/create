using front_to_back_code.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace front_to_back_code.Areas.Admin.ViewModels.Product
{
    public class CreateProductVM
    {
        public string Title { get; set; }
        public int Discount { get; set; }
        public double Price { get; set; }
       
        public int CategoryId { get; set; }
        public List<Category>? Categories { get; set; }

        [NotMapped]
        public IFormFile? Photo { get; set; }
    }
}
