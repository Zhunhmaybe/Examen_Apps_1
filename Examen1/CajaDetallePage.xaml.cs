using Examen1.Data;
using Examen1.Models;

namespace Examen1
{
    public partial class CajaDetallePage : ContentPage
    {
        private readonly FloriculturaDb _db;
        private readonly int _cajaId;
        private Caja? _cajaActual;

        public CajaDetallePage(int cajaId)
        {
            InitializeComponent();
            _db = new FloriculturaDb();
            _cajaId = cajaId;
            CargarDatos();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CargarDatos();
        }

        private void CargarDatos()
        {
            _cajaActual = _db.ObtenerCajaPorId(_cajaId);
            if (_cajaActual is null)
                return;

            lblTituloCaja.Text = $"Caja {_cajaActual.CodigoEtiqueta}";

            string infoEstado = $"Estado: {_cajaActual.Estado}";
            if (!string.IsNullOrWhiteSpace(_cajaActual.FechaCierre))
                infoEstado += $" | Cierre: {_cajaActual.FechaCierre}";
            if (!string.IsNullOrWhiteSpace(_cajaActual.MotivoReapertura))
                infoEstado += $" | Última reapertura: {_cajaActual.MotivoReapertura}";
            lblEstadoInfo.Text = infoEstado;

            ClienteEntry.Text = _cajaActual.Cliente;
            TipoCajaPicker.SelectedItem = _cajaActual.TipoCaja;
            CodigoEntry.Text = _cajaActual.CodigoEtiqueta;

            ResumenCaja resumen = _db.ObtenerResumenCaja(_cajaId);
            lblResumenTiempoReal.Text =
                $"Bonches: {resumen.BonchesValidos} / {resumen.LimiteBonches} (Rechazados: {resumen.BonchesRechazados})\n" +
                $"Total de tallos: {resumen.TotalTallos} | Variedades distintas: {resumen.VariedadesDistintas}";

            bool estaArmando = _cajaActual.Estado == "Armando";
            ClienteEntry.IsEnabled = estaArmando;
            TipoCajaPicker.IsEnabled = estaArmando;
            CodigoEntry.IsEnabled = estaArmando;
            GridAccionesArmando.IsVisible = estaArmando;
            PanelReapertura.IsVisible = !estaArmando;

            ListaBonches.ItemsSource = _db.ObtenerBonchesPorCaja(_cajaId);
        }

        private async void cmdActualizarCaja_Clicked(object? sender, EventArgs e)
        {
            if (_cajaActual is null)
                return;

            string cliente = ClienteEntry.Text?.Trim() ?? string.Empty;
            string codigo = CodigoEntry.Text?.Trim() ?? string.Empty;
            string tipo = TipoCajaPicker.SelectedItem as string ?? "QB";

            if (string.IsNullOrWhiteSpace(cliente) || string.IsNullOrWhiteSpace(codigo))
            {
                await DisplayAlertAsync("Campos vacíos", "Completa el Cliente y el Código de Etiqueta.", "OK");
                return;
            }

            (bool ok, string msg) = _db.ActualizarCaja(new Caja
            {
                Id = _cajaActual.Id,
                Cliente = cliente,
                TipoCaja = tipo,
                CodigoEtiqueta = codigo
            });

            await DisplayAlertAsync(ok ? "Éxito" : "Aviso", msg, "OK");
            CargarDatos();
        }

        private async void cmdEliminarCaja_Clicked(object? sender, EventArgs e)
        {
            (bool ok, string msg) = _db.EliminarCaja(_cajaId);
            await DisplayAlertAsync(ok ? "Éxito" : "Aviso", msg, "OK");
            if (ok)
                await Navigation.PopAsync();
        }

        private async void cmdAgregarBonche_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PushAsync(new BonchePage(_cajaId));
        }

        private async void cmdCerrarCaja_Clicked(object? sender, EventArgs e)
        {
            (bool ok, string msg) = _db.CerrarCaja(_cajaId);
            await DisplayAlertAsync(ok ? "Éxito" : "Validación", msg, "OK");
            CargarDatos();
        }

        private async void cmdReabrirCaja_Clicked(object? sender, EventArgs e)
        {
            string motivo = MotivoReaperturaEntry.Text?.Trim() ?? string.Empty;
            (bool ok, string msg) = _db.ReabrirCaja(_cajaId, motivo);
            await DisplayAlertAsync(ok ? "Éxito" : "Validación", msg, "OK");
            if (ok)
                MotivoReaperturaEntry.Text = string.Empty;
            CargarDatos();
        }

        private async void ListaBonches_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Bonche bonche)
                return;

            ListaBonches.SelectedItem = null;

            if (_cajaActual?.Estado == "Cerrada")
            {
                await DisplayAlertAsync("Caja cerrada", "Una caja cerrada no puede editarse. Reábrala primero indicando el motivo.", "OK");
                return;
            }

            await Navigation.PushAsync(new BonchePage(_cajaId, bonche));
        }

        private async void cmdVolver_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
