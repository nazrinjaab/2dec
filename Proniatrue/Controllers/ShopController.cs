using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proniatrue.DAL;
using Proniatrue.Models;
using Proniatrue.ViewModels;

namespace Proniatrue.Controllers
{
    public class ShopController : Controller
    {
        private readonly AppDbContext _context;

        public ShopController (AppDbContext context)
        {
            _context=context;
        }


        public IActionResult Shop()
        {
            return View();
        }
        public async Task <IActionResult> Details(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }

            Product? product = await _context.Products
                .Include(p=>p.ProductImages.OrderByDescending(pi=>pi.IsPrimary))
                .Include(p=>p.Category)
                .Include(p=>p.ProductTags).ThenInclude(pt=>pt.Tag)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            List<Product> relatedProducts= await _context.Products
                .Where(p=>p.CategoryId==product.CategoryId && p.Id!=id)
                .Include(p=>p.ProductImages.Where(pi=>pi.IsPrimary!=null))
                .ToListAsync();


            DetailsVM detailsVM = new()
            {
                Product = product,
                RelatedProducts=relatedProducts
            };
            return View(detailsVM);
        }
    }
}
