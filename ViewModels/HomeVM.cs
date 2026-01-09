using front_to_back_code.Controllers;
using front_to_back_code.Models;

namespace front_to_back_code.ViewModels
{
    public class HomeVM
    {
        public List<Product> Products { get; set; }
        public List<Category> Categories { get; set; }
    }
}
