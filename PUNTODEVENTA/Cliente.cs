using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Cliente")]
class Cliente
{
    public int Id { get; set; }
    [Required, MaxLength(50)]
    public string? Nombre { get; set; }
    [Required, MaxLength(50)]
    public string? PrimerApellido { get; set; }
    [MaxLength(50)]
    public string? SegundoApellido { get; set; }
    [Required, MaxLength(10)]
    public string Telefono { get; set; }

    [NotMapped]
    public List<Venta>? Ventas { get; set; }

}