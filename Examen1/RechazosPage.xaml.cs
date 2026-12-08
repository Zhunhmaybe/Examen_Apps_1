using Examen1.Data;
using Examen1.Models;

namespace Examen1
{
    public partial class RechazosPage : ContentPage
    {
        private readonly FloriculturaDb _db;

        public RechazosPage()
        {
            InitializeComponent();
            _db = new FloriculturaDb();
            CargarRechazos();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarRechazos();
        }

        private void CargarRechazos()
        {
            List<Bonche> rechazos = _db.ObtenerRechazos();
            ListaRechazos.ItemsSource = rechazos;
            lblTotalRechazos.Text = $"Total de bonches rechazados: {rechazos.Count}";
        }

        private async void cmdVolver_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
