using System.Collections.Generic;

namespace GuitarShop.Models
{
    public class ProductListViewModel
    {
        public List<Category> Categories { get; set; } = new();
        public List<Product> Products { get; set; } = new();
        public string SelectedCategory { get; set; } = "All";

        public string CheckActiveCategory(string category) =>
            category == SelectedCategory ? "active" : "";
    }
}
