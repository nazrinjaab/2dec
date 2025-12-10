using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proniatrue.DAL;
using Proniatrue.Models;
using Proniatrue.Utilities.Enums;
using Proniatrue.Utilities.Extensions;
using Proniatrue.ViewModels;

namespace Proniatrue.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task <IActionResult> Index()
        {

            var productVMs = await _context.Products
                .Select(p =>new GetAdminProductVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Image=p.ProductImages.FirstOrDefault(pi=>pi.IsPrimary==true).Image,
                    CategoryName=p.Category.Name
                })
                .ToListAsync();

            return View(productVMs);
        }
        
        public async Task <IActionResult> Create()
        {

            CreateProductVM productVM = new()
            {
                Categories=await _context.Categories.ToListAsync(),

                Tags=await _context.Tags.ToListAsync()

            };


            return View(productVM);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductVM productVM)
        {
           productVM.Categories = await _context.Categories.ToListAsync();
            productVM.Tags = await _context.Tags.ToListAsync();


            if (!ModelState.IsValid)
            {
                return View(productVM);
            }

            if (!productVM.PrimaryPhoto.ValidateType("image/"))
            {
                ModelState.AddModelError(nameof(CreateProductVM.PrimaryPhoto), "file type is not correct");
                return View();
            }
            if (!productVM.PrimaryPhoto.ValidateSize(FileSize.MB,1))
            {
                ModelState.AddModelError(nameof(CreateProductVM.PrimaryPhoto), "file siz is not correct");
                return View();
            }
            if (!productVM.SecondaryPhoto.ValidateType("image/"))
            {
                ModelState.AddModelError(nameof(CreateProductVM.SecondaryPhoto), "file type is not correct");
                return View();
            }
            if (!productVM.SecondaryPhoto.ValidateSize(FileSize.MB, 1))
            {
                ModelState.AddModelError(nameof(CreateProductVM.SecondaryPhoto), "file siz is not correct");
                return View();
            }





            bool result = productVM.Categories.Any(c=>c.Id==productVM.CategoryId);
            if (!result)
            {
                ModelState.AddModelError(nameof(CreateProductVM.CategoryId),"category does not exist(ours)");
                return View(productVM);
            }


            if (productVM.TagIds == null)
            {
                productVM.TagIds = new();
            }

           productVM.TagIds= productVM.TagIds.Distinct().ToList();

          bool tagResult= productVM.TagIds.Any(tId => !productVM.Tags.Exists(t => t.Id == tId));
            if(tagResult)
            {
                ModelState.AddModelError(nameof(CreateProductVM.TagIds), "tags are wrong");
                return View(productVM);
            }






            bool resultName=await _context.Products.AnyAsync(p=>p.Name==productVM.Name);
            if (resultName)
            {
                ModelState.AddModelError(nameof(CreateProductVM.Name), "product name already exists(ours)");
                return View(productVM);
            }




            ProductImage main = new ProductImage
            {
                Image = await productVM.PrimaryPhoto.CreateFileAsync(_env.WebRootPath, "assets", "images", "website-images"),
                IsPrimary = true,

                CreatedAt = DateTime.Now
            };

            ProductImage secondary = new ProductImage
            {
                Image = await productVM.SecondaryPhoto.CreateFileAsync(_env.WebRootPath, "assets", "images", "website-images"),
                IsPrimary = false,

                CreatedAt = DateTime.Now
            };


            Product product = new()
            {
                Name=productVM.Name,
                SKU=productVM.SKU,
                Price=productVM.Price.Value,
                Description=productVM.Description,
                CategoryId=productVM.CategoryId.Value,
                CreatedAt=DateTime.Now,
                ProductTags=productVM.TagIds.Select(tId=>new ProductTag { TagId=tId }).ToList(),
                ProductImages = new()
                {
                    main,
                    secondary
                }
            };

            string message=string.Empty;
            foreach (IFormFile file in productVM.AdditionalPhotos)
            {
                if (!file.ValidateType("image/"))
                {
                    
                    message += $"<p class=\"text-warning\">{file.FileName} file type is incorrect</p>";
                    continue;
                }
                if (!file.ValidateSize(FileSize.MB, 1))
                {
                    message += $"<p class=\"text-warning\">{file.FileName} file size is incorrect</p>";
                    continue;
                }
                


                product.ProductImages.Add(new()
                {
                    Image = await file.CreateFileAsync(_env.WebRootPath, "assets", "images", "website-images"),
                    IsPrimary = null,
                    CreatedAt = DateTime.Now
                });
            }

            TempData["imageWarning"]=message;
           

            //foreach (var tId in productVM.TagIds)
            //{
            //    product.ProductTags.Add(new ProductTag
            //    {

            //        TagId=tId
            //    });
            //}







            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
            
        }
        public async Task<IActionResult> Update(int? id)
        {
            if(id == null || id < 1)
            {
                return BadRequest();
            }
           Product? existed= await _context.Products
                .Include(p => p.ProductImages)
                .Include(p=>p.ProductTags)
                .FirstOrDefaultAsync(p=>p.Id==id);
            if (existed == null)
            {
                return NotFound();
            }

             UpdateProductVM productVM = new()
            {
                Name = existed.Name,
                SKU=existed.SKU,
                Price=existed.Price,
                Description=existed.Description,
                CategoryId=existed.CategoryId,
                TagIds=existed.ProductTags.Select(pt=>pt.TagId).ToList(),
                Categories = await _context.Categories.ToListAsync(),
                Tags=await _context.Tags.ToListAsync(),
                ProductImages = existed.ProductImages
            };




            return View(productVM);
        }




        [HttpPost]
        public async Task<IActionResult> Update(int? id,UpdateProductVM productVM)
        {

            Product? existed = await _context.Products
              .Include(p => p.ProductImages)
              .Include(p => p.ProductTags)
              .FirstOrDefaultAsync(p => p.Id == id);



            productVM.Categories = await _context.Categories.ToListAsync();
            productVM.Tags=await _context.Tags.ToListAsync();

          productVM.ProductImages= existed.ProductImages;

            if (!ModelState.IsValid)
            {
                return View(productVM);
            }

            if(productVM.PrimaryPhoto != null)
            {

                if (!productVM.PrimaryPhoto.ValidateType("image/"))
                {
                    ModelState.AddModelError(nameof(UpdateProductVM.PrimaryPhoto), "file type is not correct");
                    return View();
                }
                if (!productVM.PrimaryPhoto.ValidateSize(FileSize.MB, 1))
                {
                    ModelState.AddModelError(nameof(UpdateProductVM.PrimaryPhoto), "file siz is not correct");
                    return View();
                }
            }
            if (productVM.SecondaryPhoto != null)
            {

                if (!productVM.SecondaryPhoto.ValidateType("image/"))
                {
                    ModelState.AddModelError(nameof(UpdateProductVM.SecondaryPhoto), "file type is not correct");
                    return View();
                }
                if (!productVM.SecondaryPhoto.ValidateSize(FileSize.MB, 1))
                {
                    ModelState.AddModelError(nameof(UpdateProductVM.SecondaryPhoto), "file siz is not correct");
                    return View();
                }

            }



            bool result = productVM.Categories.Any(c => c.Id == productVM.CategoryId);
            if (!result)
            {
                ModelState.AddModelError(nameof(UpdateProductVM.CategoryId), "category does not exist(ours)");
                return View(productVM);
            }

            if (productVM.TagIds == null)
            {
                productVM.TagIds = new();
            }

            productVM.TagIds = productVM.TagIds.Distinct().ToList();

            bool tagResult = productVM.TagIds.Any(tId => !productVM.Tags.Exists(t => t.Id == tId));
            if (tagResult)
            {
                ModelState.AddModelError(nameof(CreateProductVM.TagIds), "tags are wrong");
                return View(productVM);
            }



            bool resultName = await _context.Products.AnyAsync(p => p.Name == productVM.Name && p.Id!=id);
            if (resultName)
            {
                ModelState.AddModelError(nameof(UpdateProductVM.Name), "product name already exists(ours)");
                return View(productVM);
            }

            if(productVM.PrimaryPhoto !=null)
            {
                string mainFileName = await productVM.PrimaryPhoto.CreateFileAsync(_env.WebRootPath, "assets", "images", "website-images");
              ProductImage existesdMain = existed.ProductImages.FirstOrDefault(pi => pi.IsPrimary == true);
                existesdMain.Image.DeleteFile(_env.WebRootPath, "assets", "images", "website-images");
                existed.ProductImages.Remove(existesdMain);
               
                existed.ProductImages.Add(new()
                {
                    Image = mainFileName,
                    IsPrimary = true,
                    CreatedAt = DateTime.Now
                });
            }

            if (productVM.SecondaryPhoto != null)
            {
                string secondaryFileName = await productVM.SecondaryPhoto.CreateFileAsync(_env.WebRootPath, "assets", "images", "website-images");
                ProductImage existesdSecondary = existed.ProductImages.FirstOrDefault(pi => pi.IsPrimary == false);
                existesdSecondary.Image.DeleteFile(_env.WebRootPath, "assets", "images", "website-images");
                existed.ProductImages.Remove(existesdSecondary);

                existed.ProductImages.Add(new()
                {
                    Image = secondaryFileName,
                    IsPrimary = true,
                    CreatedAt = DateTime.Now
                });
            }





            _context.ProductTags.RemoveRange(existed.ProductTags
                .Where(pt => !productVM.TagIds
                     .Exists(tId => pt.TagId == tId))
                .ToList());




             
        
            _context.ProductTags
                .AddRange(productVM.TagIds
                    .Where(tId => !existed.ProductTags
                        .Exists(pt => pt.TagId == tId))
                    .Select(tId => new ProductTag { TagId = tId, ProductId=existed.Id})
                .ToList()); 



            existed.Name = productVM.Name;
            existed.SKU = productVM.SKU;
            existed.Description = productVM.Description;
            existed.Price=productVM.Price.Value;
            existed.CategoryId=productVM.CategoryId.Value;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
    }
}
