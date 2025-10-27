using  System.ComponentModel.DataAnnotations;
namespace ApiEmpresa.Models;
public class Productos{
    [Key]
    public Int32 id_Producto { get; set; }
    public string? codigo { get; set; }
    public string? producto { get; set; }
    public string? descripcion { get; set; }
    public string? presentacion { get; set; }   
    public decimal? precio_costo { get; set; }  
    public DateTime? fecha_vencimiento { get; set; }

}
