using System.Collections.Generic;
using System.Linq;

namespace A2_cs
{
    public class Store
    {
        public string Name { get; set; }
        public List<Category> Categories { get; set; }
        public List<Cart> Carts { get; set; }

        public Store(string name, List<Category> categories, List<Cart> carts)
        {
            Name = name;
            Categories = categories ?? new List<Category>();
            Carts = carts ?? new List<Cart>();
        }

        public void AddCart(Cart cart)
        {
            if (cart != null)
            {
                Carts.Add(cart);
            }
        }

        public void AddCategory(Category category)
        {
            if (category != null)
            {
                Categories.Add(category);
            }
        }

        public Product Bestselling()
        {
            var counts = new Dictionary<Product, int>();
            foreach (var cart in Carts)
            {
                foreach (var product in cart.Products)
                {
                    if (!counts.ContainsKey(product))
                    {
                        counts[product] = 0;
                    }
                    counts[product]++;
                }
            }
            return counts.OrderByDescending(kv => kv.Value).Select(kv => kv.Key).FirstOrDefault();
        }

        public Product MostPopular()
        {
            return Categories
                .SelectMany(c => c.Products)
                .OrderByDescending(p => p.Rate)
                .FirstOrDefault();
        }
    }
}
