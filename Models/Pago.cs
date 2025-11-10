using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace InmobiliariaAPI.Models
{
    public class Pago
    {
        public int Id { get; set; }
        public int NumeroPago { get; set; }
        public int ContratoId { get; set; }
        public DateTime FechaPago { get; set; }
        public decimal Importe { get; set; }

        // Relación
        public Contrato Contrato { get; set; } = null!;
    }
}
