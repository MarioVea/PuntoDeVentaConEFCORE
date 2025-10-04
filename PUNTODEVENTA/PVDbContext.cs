using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SQLitePCL;

class PVDbContext : DbContext
{
    // Definir los DbSet
    public DbSet<Producto> Productos { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<ProductoDetalle> ProductosDetalles { get; set; }
    public DbSet<Venta> Ventas { get; set; }
    public DbSet<Proveedor> Proveedores { get; set; }
    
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
        //Configurar la tabla de productos
        modelBuilder.Entity<Producto>().HasIndex(p => p.Nombre).IsUnique();
        modelBuilder.Entity<Producto>().HasOne(p => p.Categoria).WithMany(c => c.Productos);
        modelBuilder.Entity<Producto>().HasOne(p => p.Proveedor).WithMany(pr => pr.Productos);
        modelBuilder.Entity<Producto>().HasMany(p => p.ProductosDetalles).WithOne(pd => pd.Producto);

        //Configurar la tabla de detalles de productos
        modelBuilder.Entity<ProductoDetalle>().HasKey(pd => new { pd.VentaId, pd.ProductoId });
        //Configurar la tabla de Categoria
        modelBuilder.Entity<Categoria>().HasIndex(c => c.Nombre).IsUnique();

        //Configurar tabla de clientes
        modelBuilder.Entity<Cliente>().HasMany(c => c.Ventas).WithOne(v => v.Cliente);

        //Configurar tabla de ventas
        modelBuilder.Entity<Venta>().HasMany(v => v.ProductosDetalles).WithOne(v => v.Venta);

        base.OnModelCreating(modelBuilder);
    }


}