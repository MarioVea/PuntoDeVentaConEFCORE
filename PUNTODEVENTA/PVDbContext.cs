using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

class PVDbContext : DbContext
{
    // Definir los DbSet
    public DbSet<Producto> Productos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        //Obtiene la ruta en la que se encuentra el ejecutable para 
        // luego crear la carpeta en la que se almacenara el archivo.sql
        var directorio = AppDomain.CurrentDomain.BaseDirectory;
        var rutaDb = Path.Combine(directorio, "Db");
        if (!Directory.Exists(rutaDb))
        {
            Directory.CreateDirectory(rutaDb);
        }

        var database = Path.Combine(rutaDb, "PuntoDeVenta.db");
        optionsBuilder.UseSqlite($"Data Source={database}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }


}