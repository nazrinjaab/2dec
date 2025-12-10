using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proniatrue.DAL;
using Proniatrue.Models;
//using Proniatrue.Services;
using Proniatrue.ViewModels;
//using System.Reflection;

namespace Proniatrue.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        //private readonly IEmailService _service;

        public HomeController(AppDbContext context) //IEmailService service)
        {
            //_context=new AppDbContext();
            _context = context;
           // _service = service;
        }
        public async Task <IActionResult> Index()
        {

            //_service.Send();



           
            HomeVM homeVM = new HomeVM
            {

                //Slides = slides.ToList()
                Slides = await _context.Slides
                .OrderBy(s => s.Order)
                .Take(2)
                .ToListAsync(),


                Products = await _context.Products
                .OrderBy(p => p.CreatedAt)
                .Take(8)
                .Include(p => p.ProductImages.Where(pi => pi.IsPrimary != null))
                .ToListAsync()

            };
            return View(homeVM);
            //using AppDbContext context =new AppDbContext();

            //_context.Slides.ToList();

            //List<Slide> slides = new List<Slide>()
            //{
            //    new Slide
            //    {
            //        //Id = 1,
            //        Title="basliq 1",
            //        SubTitle="Komek ",
            //        Description="NESE 1",
            //        CreatedAt=DateTime.Now,
            //        Image="1-2-524x617.png",
            //        IsDeleted=false,
            //        Order=3

            //    },
            //     new Slide
            //    {
            //         //Id=2,
            //        Title="basliq 2",
            //        SubTitle="Komek 2",
            //        Description="NESE 3",
            //        CreatedAt=DateTime.Now,
            //        Image="flowera.avif",
            //        IsDeleted=false,
            //        Order=1

            //    },
            //      new Slide
            //    {
            //          //Id=3,
            //        Title="basliq 3",
            //        SubTitle="Komek 3",
            //        Description="NESE 3",
            //        CreatedAt=DateTime.Now,
            //        Image="1-1-524x617.png",
            //        IsDeleted=false,
            //        Order=2

            //    }
            //};

            //_context.Slides.AddRange(slides);
            //_context.SaveChanges();
           
        }
    }
}
