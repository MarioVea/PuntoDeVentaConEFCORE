

using Microsoft.EntityFrameworkCore;

var db = new PVDbContext();

db.Database.EnsureDeleted();
db.Database.EnsureCreated();

CrearCategorias(db);
CrearClientes(db);
CrearProveedores(db);
CrearProductos(db);
CrearVenta(db);
CrearDetalles(db);
MostrarVentas(db);
BuscarClientePorNombre(db, "Mar");
//EliminarCategoriaPorId(db, idCat: 3);
ActualizarCategoria(db,"Lacteos y derivados");

static void BuscarClientePorNombre(PVDbContext db, string nombre)
{
    var cliente = db.Clientes.Where(c => c.Nombre.Contains(nombre)).FirstOrDefault();
    if (cliente is not null)
        System.Console.WriteLine($"Id: {cliente.Id} Nombre: {cliente.Nombre} {cliente.PrimerApellido} {cliente.SegundoApellido} Teléfono: {cliente.Telefono}");
    else
        System.Console.WriteLine("El cliente no existe");
}

void ActualizarCategoria(PVDbContext db, string nuevoNombre)
{
   var categoria = BuscarCategoriaPorNombre(db,"Lacteos");
    if (categoria is not null)
    {
        categoria.Nombre = nuevoNombre;
        db.SaveChanges();
        System.Console.WriteLine("Categoria actualizada correctamente");
    }
    else
    {
        System.Console.WriteLine("La categoria no existe");
    } 
}

static void EliminarCategoriaPorId(PVDbContext db,int idCat)
{
    var categoria = db.Categorias.Find(idCat);
    if (categoria is not null)
    {
        db.Categorias.Remove(categoria);
        db.SaveChanges();
        System.Console.WriteLine("Categoria eliminada correctamente");
    }
}
static void MostrarVentas(PVDbContext db)
{
    var ventas = db.Ventas.Include(v => v.Cliente).ToList();
    System.Console.WriteLine($"==============VENTAS REALIZADAS==============");
    foreach (var v in ventas)
    {
        System.Console.WriteLine($"Id: {v.Id}  Cliente: {v.Cliente.Nombre} {v.Cliente.PrimerApellido} {v.Cliente.SegundoApellido}  Fecha: {v.Fecha} Total: {v.Total}");
        System.Console.WriteLine("=======================================================================");
    }
}

void CrearDetalles(PVDbContext db)
{
    var venta1 = db.Ventas.Find(1);
    var venta2 = db.Ventas.Find(2);
    if (venta1 is not null)
    {
        var Detalle1 = new ProductoDetalle { VentaId = 1, ProductoId = 1, Cantidad = 2, Precio = 50, Subtotal = 100 };
        var Detalle2 = new ProductoDetalle { VentaId = 1, ProductoId = 2, Cantidad = 4, Precio = 20, Subtotal = 80 };
        db.ProductosDetalles.Add(Detalle1);
        db.ProductosDetalles.Add(Detalle2);
        venta1.Total = Detalle1.Subtotal + Detalle2.Subtotal;
        db.SaveChanges();
        System.Console.WriteLine("Detalles insertados correctamente");
    }
    else System.Console.WriteLine("La venta no existe");



    if (venta2 is not null)
    {
        var Detalle1 = new ProductoDetalle { VentaId = 2, ProductoId = 1, Cantidad = 4, Precio = 50, Subtotal = 200 };
        var Detalle2 = new ProductoDetalle { VentaId = 2, ProductoId = 2, Cantidad = 10, Precio = 20, Subtotal = 200 };
        db.ProductosDetalles.Add(Detalle1);
        db.ProductosDetalles.Add(Detalle2);
        venta2.Total = Detalle1.Subtotal + Detalle2.Subtotal;
        db.SaveChanges();
        System.Console.WriteLine("Detalles insertados correctamente");
    }
    else System.Console.WriteLine("La venta no existe");
}
static void CrearProductos(PVDbContext db)
{
    var Producto1 = new Producto { Nombre = "Coca-Cola", Precio = 25, CategoriaId = 1, ProveedorId = 1 };
    var Producto2 = new Producto { Nombre = "Chorizo", Precio = 40, CategoriaId = 2, ProveedorId = 2 };
    db.Productos.Add(Producto1);
    db.Productos.Add(Producto2);
    db.SaveChanges();
    System.Console.WriteLine("Productos insertados correctamente");
}

static void CrearCategorias(PVDbContext db)
{
    var categorias = new List<Categoria>{
    new Categoria { Nombre = "Bebidas" },
    new Categoria { Nombre = "Carnicería" },
    new Categoria { Nombre = "Lacteos" }
    };
    db.Categorias.AddRange(categorias);
    db.SaveChanges();
    Console.WriteLine("Categorias insertadas correctamente");
}

static void CrearClientes(PVDbContext db)
{
    var Cliente1 = new Cliente { Nombre = "Mario", PrimerApellido = "Soto", Telefono = "6871879067" };
    var Cliente2 = new Cliente { Nombre = "Luis", PrimerApellido = "Gonzalez", SegundoApellido = "Perez", Telefono = "6871879067" };
    db.Clientes.Add(Cliente1);
    db.Clientes.Add(Cliente2);
    db.SaveChanges();
    Console.WriteLine("Clientes insertados correctamente");
}

static void CrearProveedores(PVDbContext db)
{
    var Proveedor1 = new Proveedor { Nombre = "Coca-Cola" };
    var Proveedor2 = new Proveedor { Nombre = "Bachoco" };
    db.Proveedores.Add(Proveedor1);
    db.Proveedores.Add(Proveedor2);
    db.SaveChanges();
    Console.WriteLine("Proveedores insertados correctamente");

}

static void CrearVenta(PVDbContext db)
{
    var venta1 = new Venta { ClienteId = 1 };
    var venta2 = new Venta { ClienteId = 2 };
    db.Ventas.Add(venta1);
    db.Ventas.Add(venta2);
    db.SaveChanges();
    System.Console.WriteLine("Ventas creadas correctamente");
}

Categoria? BuscarCategoriaPorNombre(PVDbContext db,string nombre)
{
    return db.Categorias.Where(c => c.Nombre == nombre).FirstOrDefault();
}

//db.Database.EnsureCreated();
