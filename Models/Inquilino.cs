using System.ComponentModel.DataAnnotations;

namespace InmobiliariaAPI.Models
{
    public class Inquilino
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;

        public List<Contrato> Contratos { get; set; } = new();
    }
}

