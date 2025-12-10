using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proniatrue.DAL;
using Proniatrue.Models;
using Proniatrue.Utilities.Extensions;
using Proniatrue.ViewModels;

namespace Proniatrue.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SlideController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SlideController(AppDbContext context,IWebHostEnvironment env)
        {
           _context = context;
           _env = env;
           
        }
        public async Task<IActionResult> Index()
        {
           List<GetSlideVM>  slideVMs = await _context.Slides
                .AsNoTracking()
                .Select(s => new GetSlideVM
                {
                    Id = s.Id,
                    Title = s.Title,
                    Image= s.Image,
                    Order = s.Order
                })
                .ToListAsync();

           

            return View(slideVMs);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task <IActionResult> Create(CreateSlideVM slideVM)
        {

            if (!ModelState.IsValid)
            {
                return View();
            }


            if (!slideVM.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError(nameof(CreateSlideVM.Photo), "File type is incorrect");
                return View();
            }
            if (!slideVM.Photo.ValidateSize(Utilities.Enums.FileSize.MB,2))
            {
                ModelState.AddModelError(nameof(CreateSlideVM.Photo), "File type is incorrect");
                return View();
            }
            //return Content(slide.Photo.Length + " " +slide.Photo.ContentType+" "+slide.Photo.FileName);
            

            bool result = await _context.Slides.AnyAsync(s => s.Order == slideVM.Order);
            if (result)
            {
                ModelState.AddModelError(nameof(CreateSlideVM.Order), $"{slideVM.Order} Order already exist");
                return View();
            }


           

            string fileName = await slideVM.Photo.CreateFileAsync(_env.WebRootPath, "assets", "images", "website-images");



            Slide slide = new Slide()
            {
                Title = slideVM.Title,
                SubTitle=slideVM.SubTitle,
                Order = slideVM.Order,
                Description = slideVM.Description,
                Image=fileName,
                CreatedAt = DateTime.Now,
                IsDeleted=false
            };

            _context.Add(slide);



            await _context.SaveChangesAsync();


            return RedirectToAction(nameof(Index));
        }

        public async Task <IActionResult> Update (int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            
            Slide existed= await _context.Slides.FirstOrDefaultAsync(s => s.Id == id);
            if (existed == null)
            {
                return NotFound();
            }
            UpdateSlideVM slideVM = new UpdateSlideVM
            {
                Title=existed.Title,
                SubTitle=existed.SubTitle,
                Order = existed.Order,
                Description = existed.Description,
                Image=existed.Image,

            };
            return View(slideVM);
        }



        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateSlideVM slideVM)
        {
            if (!ModelState.IsValid)
            {
                return View(slideVM);
            }

            if(slideVM.Photo != null)
            {
                if (!slideVM.Photo.ValidateType("/image"))
                {
                    ModelState.AddModelError(nameof(UpdateSlideVM.Photo), "file type is incorrect");
                    return View(slideVM);
                }
                if (!slideVM.Photo.ValidateSize(Utilities.Enums.FileSize.MB, 2))
                {
                    ModelState.AddModelError(nameof(UpdateSlideVM.Photo), "file size is incorrect");
                    return View(slideVM);
                }

            }




            bool result= await _context.Slides.AnyAsync(s=>s.Order == slideVM.Order && s.Id!=id);
            if (result)
            {
                ModelState.AddModelError(nameof(UpdateSlideVM.Order), $"{slideVM.Order} Order already exist");
                return View(slideVM);
            }

            Slide existed=await _context.Slides.FirstOrDefaultAsync(s=>s.Id==id);
            if (existed == null)
            {
                return NotFound();
            }


            if(slideVM.Photo!=null)
            {
                string fileName= await slideVM.Photo.CreateFileAsync(_env.WebRootPath, "assets", "images", "website-images");
                existed.Image.DeleteFile(await slideVM.Photo.CreateFileAsync(_env.WebRootPath, "assets", "images", "website-images"));
                existed.Image = fileName;
              
            }




            existed.Title = slideVM.Title;
            existed.SubTitle = slideVM.SubTitle;
            existed.Description = slideVM.Description;
            existed.Order = slideVM.Order;    
       


           _context.Update(existed);
            await _context.SaveChangesAsync();



            return RedirectToAction(nameof(Index));
        }


        public async Task <IActionResult> Delete(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }

            Slide existed = await _context.Slides.FirstOrDefaultAsync(s => s.Id == id);
            if (existed == null)
            {
                return NotFound();
            }

            existed.Image.DeleteFile(_env.WebRootPath, "assets", "images", "website-images");

            _context.Remove(existed);
            await _context.SaveChangesAsync();



            return RedirectToAction(nameof(Index));
        }
    }
}
