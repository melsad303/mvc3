using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Practica.Data;
using MVC_Practica.Models;
using MVC_Practica.ViewModels;

namespace MVC_Practica.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;   //Bu yazilis adlanir Dependency Injection adlanir
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        //public async Task<IActionResult> Index()
        //{
        //    List<Work> works = await _context.Works.ToListAsync();
        //    List<Category> categories = await _context.Categories.ToListAsync();

        //    HomeVm response = new()
        //    {
        //        Works = works,
        //        Categories = await _context.Categories.ToListAsync()
        //    };

        //    return View(response);
        //}


        //qisa yazilis
        public async Task<IActionResult> Index()

        {
            return View(new HomeVm
            {


                Works = await _context.Works.Include(m=> m.Images).ToListAsync(),
                Categories = await _context.Categories.Where(m=>m.Works.Count !=0).ToListAsync(),
                Sliders = await _context.Sliders.ToListAsync(),
                SliderImage = await _context.SliderImages.FirstOrDefaultAsync()
            });

        }   
    }
}

