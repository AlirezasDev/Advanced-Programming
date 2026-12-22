using System.Collections.Generic;
using System.Linq;

namespace A2_cs
{
    public class Cart
    {
        public string Owner { get; set; }
        public List<Product> Products { get; set; }

        public Cart(string owner, List<Product> products)
        {
            Owner = owner;
            Products = products ?? new List<Product>();
        }

        public void AddProduct(Product product)
        {
            if (product != null)
            {
                Products.Add(product);
            }
        }

        public int CalculatePrice()
        {
            return Products.Sum(p => p.Price);
        }
    }
}
