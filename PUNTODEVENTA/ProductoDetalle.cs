using System.ComponentModel.DataAnnotations.Schema;

class ProductoDetalle
{
    [ForeignKey("FK_ProductoDetalle-VentaId_Venta_Id")]
    public int VentaId { get; set; }
    [ForeignKey("FK_ProductoDetalle_ProductoId_Producto_Id")]
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public decimal Precio { get; set; }
    public decimal Subtotal { get; set; }
    [NotMapped]
    public Venta? Venta { get; set; }
    [NotMapped]
    public Producto? Producto { get; set; }
}