using front_to_back_code.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace front_to_back_code.Models
{
    public class Product : BaseEntity
    {


        public string Title { get; set; }
        public int Discount { get; set; }
        public double Price { get; set; }
        public string? Image { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }


 

    }
}

