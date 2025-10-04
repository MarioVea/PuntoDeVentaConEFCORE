using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Producto")]
class Producto
{
    public int Id { get; set; }
    [Required, MaxLength(50)]
    public string Nombre { get; set; }
    [Required]
    public decimal Precio { get; set; }
    [ForeignKey("FK_Producto_ProveedorId_Proveedor_Id")]
    public int ProveedorId { get; set; }
    [ForeignKey("FK_Producto_CategoriaId_Categoria_Id")]
    public int CategoriaId { get; set; }


    //Muchos Productos pertenecen a una categoria
    [NotMapped]
    public Categoria? Categoria { get; set; }
    [NotMapped]
    public Proveedor? Proveedor { get; set; }
    [NotMapped]
    public List<ProductoDetalle>? ProductosDetalles { get; set; }

}
