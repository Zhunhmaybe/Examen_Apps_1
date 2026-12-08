using System.Globalization;
using Examen1.Data;
using Examen1.Models;

namespace Examen1
{
    public partial class VariedadesPage : ContentPage
    {
        private readonly FloriculturaDb _db;

        public VariedadesPage()
        {
            InitializeComponent();
            _db = new FloriculturaDb();
            CargarVariedades();
        }

        private void CargarVariedades()
        {
            ListaVariedades.ItemsSource = _db.ObtenerVariedades();
        }

        private async void cmdAgregarVariedad_Clicked(object? sender, EventArgs e)
        {
            string nombre = NombreEntry.Text?.Trim() ?? string.Empty;
            string color = ColorEntry.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(color))
            {
                await DisplayAlertAsync("Campos vacíos", "Ingresa el Nombre y el Color de la variedad.", "OK");
                return;
            }

            if (!double.TryParse(MinEntry.Text?.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double minCm) ||
                !double.TryParse(MaxEntry.Text?.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double maxCm) ||
                minCm <= 0 || maxCm < minCm)
            {
                await DisplayAlertAsync("Rango inválido", "Ingresa longitudes mínimas y máximas válidas.", "OK");
                return;
            }

            _db.InsertarVariedad(new Variedad
            {
                Nombre = nombre,
                Color = color,
                LongitudMinCm = minCm,
                LongitudMaxCm = maxCm
            });

            NombreEntry.Text = string.Empty;
            ColorEntry.Text = string.Empty;
            MinEntry.Text = string.Empty;
            MaxEntry.Text = string.Empty;
            CargarVariedades();
            await DisplayAlertAsync("Éxito", "Variedad agregada al catálogo.", "OK");
        }

        private async void cmdVolver_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
