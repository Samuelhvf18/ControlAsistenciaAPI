namespace ControlAsistenciaAPI.Models
{
    public class QuejaReclamo
    {
        public int Id { get; set; }
        public int DocenteId { get; set; }
        public string CodigoDocente { get; set; } = string.Empty;
        public int PeriodoId { get; set; }
        public int CarreraId { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime? FechaIncidente { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaResolucion { get; set; }

        // Propiedades de navegación
        public Docente? Docente { get; set; }
        public PeriodoAcademico? Periodo { get; set; }
        public Carrera? Carrera { get; set; }
    }
}