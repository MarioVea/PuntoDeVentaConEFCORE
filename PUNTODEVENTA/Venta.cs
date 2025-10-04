using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
[Table("Venta")]
class Venta
{
    public int Id { get; set; }
    [ForeignKey("FK_Venta_ClienteId_Cliente_Id")]
    public int ClienteId { get; set; }
    [Required, DefaultValue("SYSDATE()")]
    public DateTime Fecha { get; set; }
    public decimal Total { get; set; }

    [NotMapped]
    public List<ProductoDetalle>? ProductosDetalles { get; set; }
    [NotMapped]
    public Cliente? Cliente { get; set; }
}