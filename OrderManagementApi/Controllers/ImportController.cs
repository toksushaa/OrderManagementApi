using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementApi.Data;
using OrderManagementApi.Models;

namespace OrderManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImportController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public ImportController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    [HttpPost("products")]
    [Authorize(Roles = "Seller")]
    public async Task<IActionResult> ImportProducts()
    {
        var items = new[]
        {
            new { Name = "Мягкая лежанка «Облачко»", Desc = "Идеальное место для сна вашего пушистика. Нежный плюш.", Price = 1500m, Stock = 10, Discount = 15, Url = "https://i.pinimg.com/736x/77/98/a5/7798a5ed1a970c45d6d5dee4c01728a9.jpg" },
            new { Name = "Игрушка «Дразнилка с перьями»", Desc = "Любимая забава активных котиков.", Price = 350m, Stock = 25, Discount = 10, Url = "https://i.pinimg.com/1200x/d8/12/10/d812109542d163adb643f873d5cbcd52.jpg" },
            new { Name = "Корм Royal Canin для котят", Desc = "Полнорационный сухой корм. 2 кг.", Price = 2200m, Stock = 15, Discount = 5, Url = "https://i.pinimg.com/1200x/2e/5c/e9/2e5ce9ae92a3658cdde3f0beabac71f1.jpg" },
            new { Name = "Домик-пещера «Уют»", Desc = "Закрытый домик из плотного фетра.", Price = 2800m, Stock = 5, Discount = 20, Url = "https://i.pinimg.com/736x/d4/84/0a/d4840a0b3ccbdc63de45876126655aea.jpg" },
            new { Name = "Когтеточка «Столбик»", Desc = "Высокая когтеточка из сизаля.", Price = 1900m, Stock = 8, Discount = 0, Url = "https://i.pinimg.com/736x/cc/1b/b5/cc1bb58e21233da75714e4cbecffaa3e.jpg" },
            new { Name = "Керамическая миска «Котик»", Desc = "Миска с ушками.", Price = 750m, Stock = 20, Discount = 10, Url = "https://i.pinimg.com/1200x/6f/82/db/6f82db1458d13b7b7c329c7fa518ea61.jpg" },
            new { Name = "Шлейка для прогулок", Desc = "Безопасная шлейка с поводком.", Price = 1200m, Stock = 12, Discount = 25, Url = "https://i.pinimg.com/736x/2d/5e/7f/2d5e7f90f202f3f5344bdacc167661b6.jpg" },
            new { Name = "Расческа-пуходерка", Desc = "Удаляет лишнюю шерсть без боли.", Price = 600m, Stock = 30, Discount = 0, Url = "https://i.pinimg.com/1200x/1b/92/40/1b92402f3a0472ca4bcc880bf23b8cd8.jpg" },
            new { Name = "Лакомство «Витаминки»", Desc = "Подушечки с витаминами.", Price = 450m, Stock = 50, Discount = 15, Url = "https://i.pinimg.com/736x/50/d0/1d/50d01d076539aab10ca6ea55816c304f.jpg" },
            new { Name = "Переноска «Космос»", Desc = "Удобная переноска для поездок.", Price = 3200m, Stock = 4, Discount = 30, Url = "https://i.pinimg.com/736x/17/bb/20/17bb20b308c0d1ee81d7ed4e13109c23.jpg" },
            new { Name = "Фонтан для воды", Desc = "Постоянный доступ к свежей воде.", Price = 2500m, Stock = 7, Discount = 10, Url = "https://i.pinimg.com/736x/2f/23/d1/2f23d12d3a38f7eb0349c1aa3cc68604.jpg" },
            new { Name = "Ошейник с бантиком", Desc = "Стильный розовый ошейник.", Price = 400m, Stock = 40, Discount = 0, Url = "https://i.pinimg.com/736x/2e/77/03/2e77035894b60b62536b3c034249b366.jpg" },
            new { Name = "Лазерная указка", Desc = "Бесконечный источник веселья.", Price = 250m, Stock = 100, Discount = 20, Url = "https://i.pinimg.com/736x/de/32/c7/de32c76cd8c94fcc53f106ab2f058c1c.jpg" },
            new { Name = "Мячик с бубенчиком", Desc = "Набор из 3-х мячиков.", Price = 300m, Stock = 60, Discount = 0, Url = "https://i.pinimg.com/1200x/ed/3e/ad/ed3eadbdf84c7156a8f7193aed7ccb91.jpg" },
            new { Name = "Шампунь для кошек", Desc = "Гипоаллергенный шампунь.", Price = 850m, Stock = 18, Discount = 10, Url = "https://i.pinimg.com/1200x/d2/06/97/d206978e22d2f3a09587d672db7a04c1.jpg" },
            new { Name = "Наполнитель для туалета", Desc = "Комкующийся бентонитовый наполнитель.", Price = 650m, Stock = 22, Discount = 5, Url = "https://i.pinimg.com/736x/78/44/c8/7844c87aeb5b82a2b016d969a40398ff.jpg" },
            new { Name = "Уютный свитер", Desc = "Вязаный свитер для холодной зимы.", Price = 1100m, Stock = 9, Discount = 35, Url = "https://i.pinimg.com/736x/58/76/6a/58766ab025337950a3dba7d60a1ed5a4.jpg" },
            new { Name = "Когтеточка-домик", Desc = "Двухэтажный комплекс.", Price = 4500m, Stock = 3, Discount = 15, Url = "https://i.pinimg.com/736x/9d/45/70/9d45702523256a36b377e20da78e708b.jpg" },
            new { Name = "Зубная щетка и паста", Desc = "Набор для гигиены.", Price = 550m, Stock = 14, Discount = 0, Url = "https://i.pinimg.com/1200x/49/22/41/4922413440a32a25709dc4e02d17332e.jpg" },
            new { Name = "Сумка-переноска «Клетка»", Desc = "Жесткий каркас.", Price = 3800m, Stock = 6, Discount = 20, Url = "https://images.unsplash.com/photo-1543466835-00a7907e9de1?w=500" }
        };

        var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var user = await _context.Users.FindAsync(userId);
        var uploads = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(uploads);

        using var http = new HttpClient();
        http.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");

        int ok = 0;
        foreach (var item in items)
        {
            string? imageUrl = null;
            try
            {
                var bytes = await http.GetByteArrayAsync(item.Url);
                var fileName = $"{Guid.NewGuid()}.jpg";
                await System.IO.File.WriteAllBytesAsync(Path.Combine(uploads, fileName), bytes);
                imageUrl = $"/uploads/{fileName}";
                ok++;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Не скачалось: " + item.Name + " — " + ex.Message);
            }

            _context.Products.Add(new Product
            {
                Name = item.Name,
                Description = item.Desc,
                Price = item.Price,
                StockQuantity = item.Stock,
                DiscountPercent = item.Discount,
                ImageUrl = imageUrl,
                SellerId = userId,
                SellerName = user?.Username ?? "Unknown"
            });
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Импортировано", total = items.Length, images = ok });
    }
}