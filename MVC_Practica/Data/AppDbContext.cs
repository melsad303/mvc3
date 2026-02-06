using Microsoft.EntityFrameworkCore;
using MVC_Practica.Models;

namespace MVC_Practica.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<SliderImage> SliderImages { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Work> Works { get; set; }
        public DbSet<WorkImage> WorkImages { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> option) : base(option) { }    
    }
}   
