namespace InmobiliariaAPI.Models
{
    public class Propietario
    {
        public int Id { get; set; }  // 👈 ESTA propiedad es clave primaria

        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
    
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
       

        // Relación con Inmuebles
        public List<Inmueble> Inmuebles { get; set; } = new List<Inmueble>();
    }
}
