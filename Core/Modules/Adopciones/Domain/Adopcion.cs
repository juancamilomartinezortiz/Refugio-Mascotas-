namespace Core.Modules.Adopciones.Domain
{
    public class Adopcion
    {
        public int IdAdopcion { get; set; }
        public string FechaAdopcion { get; set; } = string.Empty;
        public string? Observaciones { get; set; }
        public string Estado { get; set; } = "completada";
        public int IdUsuario { get; set; }
        public int IdMascota { get; set; }
    }
}