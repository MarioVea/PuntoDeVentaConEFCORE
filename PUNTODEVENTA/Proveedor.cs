using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Proveedor")]
class Proveedor
{
    public int Id { get; set; }
    [Required, MaxLength(50)]
    public string? Nombre { get; set; }

    [NotMapped]
    public List<Producto>? Productos { get; set; }
}