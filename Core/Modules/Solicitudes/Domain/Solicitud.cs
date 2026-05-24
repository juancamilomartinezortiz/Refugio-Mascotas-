namespace Core.Modules.Solicitudes.Domain
{
    public class Solicitud
    {
        public int IdSolicitud { get; set; }
        public string FechaSolicitud { get; set; } = string.Empty;
        public string EstadoSolicitud { get; set; } = "pendiente";
        public string? Mensaje { get; set; }
        public int IdUsuario { get; set; }
        public int IdMascota { get; set; }
    }
}