using FruitablesFrontToBack.Data;
using FruitablesFrontToBack.Models;
using FruitablesFrontToBack.ViewModels;
using FruitablesFrontToBack.ViewModels.ShopVMs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FruitablesFrontToBack.Controllers
{
    public class ShopController : Controller
    {
        private readonly AppDbContext _context;

        public ShopController(AppDbContext context)
        {
            _context = context;
        }

      
        public async Task<IActionResult> Index(int? categoryId, string? sort, decimal? maxPrice)
        {
         
            IQueryable<Product> query = _context.Products
                .Where(p => !p.IsDeleted)
                .Include(p => p.Category);

         
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

           
            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

        
            query = sort switch
            {
                "price_desc" => query.OrderByDescending(p => p.Price),
                "price_asc" => query.OrderBy(p => p.Price),
                "name_asc" => query.OrderBy(p => p.Name),
                "name_desc" => query.OrderByDescending(p => p.Name),
                _ => query.OrderBy(p => p.Id) 
            };

            var products = await query.ToListAsync();
            var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();

            var vm = new ShopIndexVM
            {
                Products = products,
                Categories = categories,
                SelectedCategoryId = categoryId,
                Sort = sort,
                MaxPrice = maxPrice
            };

            return View(vm);
        }
    }
}
