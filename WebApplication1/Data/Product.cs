

namespace WebApplication1.Data
{
    public class Product
    {
        public  int Id { get; private set; }
        public  string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public  int Stock { get; set; }
        public DateTime CreatedAt { get; private set; } = DateTime.Now;
        
        public Product(string name , decimal price,int stock)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException("Name is Required !",nameof(name));
            if(price < 0)
                throw new ArgumentOutOfRangeException(nameof(price),"Price cannot be negative.");
            if (stock < 0)
                throw new ArgumentOutOfRangeException(nameof(stock),"stock cannot be negative.");
            Name = name;
            Price = price;
            Stock = stock;
        }

        private Product() { }
    }
}
