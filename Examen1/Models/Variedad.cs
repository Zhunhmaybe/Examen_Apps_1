namespace Examen1.Models
{
    public class Variedad
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public double LongitudMinCm { get; set; }
        public double LongitudMaxCm { get; set; }

        public string Resumen => $"{Nombre} ({Color}, {LongitudMinCm:G4}-{LongitudMaxCm:G4} cm)";

        public override string ToString() => Resumen;
    }
}
