using FruitablesFrontToBack.Models;
using System.Collections.Generic;

namespace FruitablesFrontToBack.ViewModels.ShopVMs
{
    public class ShopIndexVM
    {
        public IEnumerable<Product> Products { get; set; } = new List<Product>();
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
        public int? SelectedCategoryId { get; set; }
        public string? Sort { get; set; }
        public decimal? MaxPrice { get; set; }
    }
}