using Microsoft.EntityFrameworkCore;
using Swagger.Models;
using System.Collections.Generic;

namespace Swagger.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Estudiante> Estudiantes { get; set; }
    }
}