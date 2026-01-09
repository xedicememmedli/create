using front_to_back_code.Models;

namespace front_to_back_code.Areas.Admin.ViewModels.Product
{
    public class GetProductVM
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Discount { get; set; }
        public double Price { get; set; }
        public string? Image { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
