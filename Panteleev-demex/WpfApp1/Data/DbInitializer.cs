using System.Linq;
using WpfApp1.Models;

namespace WpfApp1.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext db)
        {
            db.Database.EnsureCreated(); // Создаст файл базы shop.db

            if (!db.Users.Any())
            {
                db.Users.AddRange(
                    new User { Role = "Администратор", FullName = "Никифорова Весения Николаевна", Login = "94d5ous@gmail.com", Password = "uzWC67" },
                    new User { Role = "Менеджер", FullName = "Степанов Михаил Артёмович", Login = "1diph5e@tutanota.com", Password = "8ntwUp" },
                    new User { Role = "Авторизированный клиент", FullName = "Михайлюк Анна Вячеславовна", Login = "5d4zbu@tutanota.com", Password = "rwVDh9" }
                );
            }

            if (!db.Products.Any())
            {
                db.Products.AddRange(
                    new Product { Article = "А112Т4", Name = "Ботинки", Price = 4990, Supplier = "Kari", Manufacturer = "Kari", Category = "Женская обувь", Discount = 3, StockQuantity = 6, Description = "Женские Ботинки демисезонные kari", Photo = "1.jpg" },
                    new Product { Article = "F635R4", Name = "Ботинки", Price = 3244, Supplier = "Обувь для вас", Manufacturer = "Marco Tozzi", Category = "Женская обувь", Discount = 2, StockQuantity = 13, Description = "Ботинки Marco Tozzi женские демисезонные", Photo = "2.jpg" }
                );
            }
            db.SaveChanges();
        }
    }
}