namespace Examen1.Models
{
    public class Caja
    {
        public int Id { get; set; }
        public string Cliente { get; set; } = string.Empty;
        public string TipoCaja { get; set; } = "QB";
        public string CodigoEtiqueta { get; set; } = string.Empty;
        public string Estado { get; set; } = "Armando";
        public string FechaCierre { get; set; } = string.Empty;
        public string MotivoReapertura { get; set; } = string.Empty;

        public string DetalleLista => $"Cliente: {Cliente} | Tipo: {TipoCaja} | Estado: {Estado}";
    }
}
