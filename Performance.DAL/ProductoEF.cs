using Microsoft.EntityFrameworkCore;
using Performance.EN;
using System;
using System.Collections.Generic;
using System.Text;

namespace Performance.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Producto> Productos { get; set; }
    }


    public class ProductoEF
    {
        private readonly AppDbContext _context;

        public ProductoEF(AppDbContext context)
        {
            _context = context;
        }

        public List<Producto> Listar()
        {
            return _context.Productos
                .AsNoTracking()
                .ToList();
        }
    }
}
