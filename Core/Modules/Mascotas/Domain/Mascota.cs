namespace Core.Modules.Mascotas.Domain
{
    public class Mascota
    {
        public int IdMascota { get; set; }
        public string? Nombre { get; set; }
        public string Especie { get; set; } = string.Empty;
        public string? Raza { get; set; }
        public int? Edad { get; set; }
        public string Estado { get; set; } = "abandonada";
        public string FechaRegistro { get; set; } = string.Empty;
        public int IdUsuario { get; set; }
    }
}