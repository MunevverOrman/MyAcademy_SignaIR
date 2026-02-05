using Microsoft.EntityFrameworkCore;
using MyAcademy_SignaIR.Models;

namespace MyAcademy_SignaIR
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions options): base(options) 
        {
            
        }


        public DbSet<Product>Products { get; set; }


    }
}
