using Microsoft.EntityFrameworkCore;
namespace ApiEmpresa.Models;

public class Conexiones : DbContext
{
    
        public Conexiones(DbContextOptions<Conexiones> options)
        : base(options)
    {
    }

   
    public DbSet<Productos> productos { get; set; } = null!;
    
}