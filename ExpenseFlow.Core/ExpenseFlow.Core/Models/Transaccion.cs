using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpenseFlow.Core.Models
{
    public class Transaccion 
    {
        [Key]
        public int Id { get; set; }
        public DateTime Fecha1 { get; set; }
        public DateTime Fecha2 { get; set; }
        public string Referencia { get; set; } = "";
        public string Entidad { get; set; } = "";

        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }
        public string? CodigoCategoria1 { get; set; }
        public string? CodigoCategoria2 { get; set; }
        public string? Categoria { get; set; }


        public void GetInfo()
        {
            Console.WriteLine($"Fecha1: {this.Fecha1} \nFecha2: {this.Fecha2} \nReferencia: {this.Referencia} \nEntidad: {this.Entidad} \nMonto: {this.Monto} \nCodCategoria1: {this.CodigoCategoria1} \nCodCategoria2: {this.CodigoCategoria2} \nCategoria: {this.Categoria}");
        }
    }
}
