namespace A2_cs
{
    public class Product
    {
        public ID Id { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
        public double Rate { get; set; }

        public Product(ID id, string name, int price, double rate)
        {
            Id = id;
            Name = name;
            Price = price;
            Rate = rate;
        }
    }
}
