using System.Collections.Generic;
using System.Linq;

namespace A2_cs
{
    public class Category
    {
        public ID Id { get; set; }
        public List<Product> Products { get; set; }

        public Category(ID id, List<Product> products)
        {
            Id = id;
            Products = products ?? new List<Product>();
        }

        public void AddProduct(Product product)
        {
            if (product != null && product.Id == Id)
            {
                Products.Add(product);
            }
        }

        public List<Product> FilterByPrice(int minPrice, int maxPrice)
        {
            return Products.Where(p => p.Price >= minPrice && p.Price <= maxPrice).ToList();
        }
    }
}
