using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

class Producto
{
    public int Id { get; set; }
    [Required,MaxLength(50)]
    public string Nombre { get; set; }
    [Required]
    public decimal Precio { get; set; }
    [NotMapped]
    public int Proveedor { get; set; }
    [NotMapped]
    public int TipoDeProducto { get; set; }

}