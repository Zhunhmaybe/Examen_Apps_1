namespace Examen1.Models
{
    public class Bonche
    {
        public int Id { get; set; }
        public int CajaId { get; set; }
        public int VariedadId { get; set; }
        public string Bloque { get; set; } = string.Empty;
        public string Cosechador { get; set; } = string.Empty;
        public int Tallos { get; set; }
        public double LongitudCm { get; set; }
        public bool Rechazado { get; set; }
        public string CausaRechazo { get; set; } = string.Empty;

        public string VariedadNombre { get; set; } = string.Empty;
        public string CodigoCaja { get; set; } = string.Empty;
        public string ClienteCaja { get; set; } = string.Empty;

        public string EstadoTexto => Rechazado ? $"RECHAZADO ({CausaRechazo})" : "Aprobado";
        public string LineaDetalle => $"Bloque: {Bloque} | Cosechador: {Cosechador} | {LongitudCm:G4} cm | {Tallos} tallos";
        public string LineaRechazo => $"Caja: {CodigoCaja} ({ClienteCaja}) | Variedad: {VariedadNombre} | Bloque: {Bloque} | Cosechador: {Cosechador}";
        public string DetalleRechazo => $"Longitud: {LongitudCm:G4} cm | Tallos: {Tallos} | Causa: {CausaRechazo}";
    }
}
