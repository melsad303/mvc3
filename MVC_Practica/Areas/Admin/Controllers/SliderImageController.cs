using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Practica.Data;
using MVC_Practica.Models;

namespace MVC_Practica.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderImageController : Controller
    {
        private readonly AppDbContext _context;
        public SliderImageController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _context.SliderImages.ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null) return BadRequest();
            SliderImage sliderImage = await _context.SliderImages.FirstOrDefaultAsync(m => m.Id == id);

            if (sliderImage is null) return NotFound();
            return View(sliderImage);
         
        }
    }
}
