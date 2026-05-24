namespace Core.Modules.Reportes.Domain
{
    public class Reporte
    {
        public int IdReporte { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public string Ubicacion { get; set; } = string.Empty;
        public string FechaReporte { get; set; } = string.Empty;
        public string EstadoReporte { get; set; } = "pendiente";
        public int IdUsuario { get; set; }
        public int? IdMascota { get; set; }
    }
}