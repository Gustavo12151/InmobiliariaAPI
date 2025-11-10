using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InmobiliariaAPI.Models
{
    public class Contrato
    {
        public int Id { get; set; }
        public int InmuebleId { get; set; }
        public int InquilinoId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public decimal MontoMensual { get; set; }
        public bool Activo { get; set; }

        // Relaciones
        public Inmueble Inmueble { get; set; } = null!;
        public Inquilino Inquilino { get; set; } = null!;
        public List<Pago> Pagos { get; set; } = new();
    }
}
