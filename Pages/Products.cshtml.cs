using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HomeWorksWeb.Pages
{
    public class ProductsModel : PageModel
    {
        public List<Product> Products { get; set; } = new List<Product>();

        public void OnGet()
        {
            Products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Ноутбук Lenovo IdeaPad",
                    Price = 25999.99m,
                    Quantity = 15,
                    IsAvailable = true,
                    IsDiscounted = true,
                    CreatedDate = new DateTime(2024, 11, 10),
                    Category = ProductCategory.Electronics
                },
                new Product
                {
                    Id = 2,
                    Name = "Органічне молоко 2.5%",
                    Price = 45.50m,
                    Quantity = 0,
                    IsAvailable = false,
                    IsDiscounted = false,
                    CreatedDate = new DateTime(2025, 1, 20),
                    Category = ProductCategory.Food
                },
                new Product
                {
                    Id = 3,
                    Name = "Чоловіча сорочка Calvin Klein",
                    Price = 1599.00m,
                    Quantity = 8,
                    IsAvailable = true,
                    IsDiscounted = false,
                    CreatedDate = new DateTime(2024, 12, 5),
                    Category = ProductCategory.Clothing
                },
                new Product
                {
                    Id = 4,
                    Name = "Програмування на C# для початківців",
                    Price = 450.00m,
                    Quantity = 25,
                    IsAvailable = true,
                    IsDiscounted = true,
                    CreatedDate = new DateTime(2024, 9, 15),
                    Category = ProductCategory.Books
                },
                new Product
                {
                    Id = 5,
                    Name = "Бездротові навушники Sony WH-1000XM5",
                    Price = 12499.00m,
                    Quantity = 3,
                    IsAvailable = true,
                    IsDiscounted = false,
                    CreatedDate = new DateTime(2024, 10, 25),
                    Category = ProductCategory.Electronics
                },
                new Product
                {
                    Id = 6,
                    Name = "Шоколадні цукерки асорті",
                    Price = 185.00m,
                    Quantity = 50,
                    IsAvailable = true,
                    IsDiscounted = true,
                    CreatedDate = new DateTime(2025, 1, 18),
                    Category = ProductCategory.Food
                }
            };
        }

        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public int Quantity { get; set; }
            public bool IsAvailable { get; set; }
            public bool IsDiscounted { get; set; }
            public DateTime CreatedDate { get; set; }
            public ProductCategory Category { get; set; }
        }
    }

    public enum ProductCategory
    {
        Electronics,
        Food,
        Clothing,
        Books
    }
}