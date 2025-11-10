namespace InmobiliariaAPI.Models
{
    public class Inmueble
    {
        public int Id { get; set; }  // 👈 Clave primaria

        public string Direccion { get; set; } = string.Empty;
        public string Uso { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        
        public decimal Precio { get; set; }
        public bool Habilitado { get; set; } = false;
        public string? Imagen { get; set; }

        // Relación con propietario
        public int PropietarioId { get; set; }  // 👈 Clave foránea
        public Propietario? Propietario { get; set; }  // navegación
    }
}
