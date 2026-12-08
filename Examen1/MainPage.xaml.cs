using Examen1.Data;
using Examen1.Models;

namespace Examen1
{
    public partial class MainPage : ContentPage
    {
        private readonly FloriculturaDb _db;

        public MainPage()
        {
            InitializeComponent();
            _db = new FloriculturaDb();
            TipoCajaPicker.SelectedIndex = 0;
            CargarCajas();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarCajas();
        }

        private void CargarCajas()
        {
            ListaCajas.ItemsSource = _db.ObtenerCajas();
        }

        private async void cmdCrearCaja_Clicked(object? sender, EventArgs e)
        {
            string cliente = ClienteEntry.Text?.Trim() ?? string.Empty;
            string codigo = CodigoEntry.Text?.Trim() ?? string.Empty;
            string tipo = TipoCajaPicker.SelectedItem as string ?? "QB";

            if (string.IsNullOrWhiteSpace(cliente) || string.IsNullOrWhiteSpace(codigo))
            {
                await DisplayAlertAsync("Campos vacíos", "Ingresa el Cliente y el Código de Etiqueta.", "OK");
                return;
            }

            Caja nueva = _db.InsertarCaja(new Caja
            {
                Cliente = cliente,
                TipoCaja = tipo,
                CodigoEtiqueta = codigo
            });

            ClienteEntry.Text = string.Empty;
            CodigoEntry.Text = string.Empty;
            CargarCajas();
            await DisplayAlertAsync("Éxito", $"Caja {nueva.CodigoEtiqueta} creada.", "OK");
        }

        private async void ListaCajas_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Caja caja)
                return;

            ListaCajas.SelectedItem = null;
            await Navigation.PushAsync(new CajaDetallePage(caja.Id));
        }

        private async void cmdRechazos_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new RechazosPage());
        }

        private async void cmdVariedades_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new VariedadesPage());
        }
    }
}
