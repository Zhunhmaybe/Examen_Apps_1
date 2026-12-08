using System.Globalization;
using Examen1.Data;
using Examen1.Models;

namespace Examen1
{
    public partial class BonchePage : ContentPage
    {
        private readonly FloriculturaDb _db;
        private readonly int _cajaId;
        private readonly int _boncheId;
        private readonly bool _esEdicion;

        public BonchePage(int cajaId)
        {
            InitializeComponent();
            _db = new FloriculturaDb();
            _cajaId = cajaId;
            _esEdicion = false;

            Title = "Nuevo Bonche";
            lblTitulo.Text = "Nuevo Bonche";
            lblId.IsVisible = false;
            IdEntry.IsVisible = false;

            CargarVariedades();
            ConfigurarBotones();
        }

        public BonchePage(int cajaId, Bonche boncheEditar)
        {
            InitializeComponent();
            _db = new FloriculturaDb();
            _cajaId = cajaId;
            _boncheId = boncheEditar.Id;
            _esEdicion = true;

            Title = "Editar Bonche";
            lblTitulo.Text = "Editar Bonche";

            CargarVariedades(boncheEditar.VariedadId);
            IdEntry.Text = boncheEditar.Id.ToString();
            BloqueEntry.Text = boncheEditar.Bloque;
            CosechadorEntry.Text = boncheEditar.Cosechador;
            LongitudEntry.Text = boncheEditar.LongitudCm.ToString(CultureInfo.InvariantCulture);
            RechazadoSwitch.IsToggled = boncheEditar.Rechazado;
            CausaEntry.Text = boncheEditar.CausaRechazo;
            ActualizarTallosEnVivo();
            ConfigurarBotones();
        }

        private void ConfigurarBotones()
        {
            cmdGuardar.IsVisible = !_esEdicion;
            cmdActualizar.IsVisible = _esEdicion;
            cmdBorrar.IsVisible = _esEdicion;
            Grid.SetRow(cmdCancelar, _esEdicion ? 2 : 1);
        }

        private void CargarVariedades(int? variedadIdSeleccionar = null)
        {
            List<Variedad> variedades = _db.ObtenerVariedades();
            VariedadPicker.ItemsSource = variedades;

            if (variedadIdSeleccionar.HasValue)
            {
                VariedadPicker.SelectedItem = variedades.FirstOrDefault(v => v.Id == variedadIdSeleccionar.Value);
            }
            else if (variedades.Count > 0)
            {
                VariedadPicker.SelectedIndex = 0;
            }
        }

        private void ActualizarTallosEnVivo()
        {
            if (double.TryParse(
                    LongitudEntry.Text?.Trim().Replace(',', '.'),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out double longitud))
            {
                int tallos = FloriculturaDb.CalcularTallos(longitud);
                lblTallosCalculados.Text = $"Tallos calculados: {tallos}";
            }
            else
            {
                lblTallosCalculados.Text = "Tallos calculados: -";
            }
        }

        private void LongitudEntry_TextChanged(object? sender, TextChangedEventArgs e)
        {
            ActualizarTallosEnVivo();
        }

        private void RechazadoSwitch_Toggled(object? sender, ToggledEventArgs e)
        {
            lblCausa.IsVisible = e.Value;
            CausaEntry.IsVisible = e.Value;
            if (!e.Value)
                CausaEntry.Text = string.Empty;
        }

        private async Task<Bonche?> LeerBoncheDesdeFormularioAsync()
        {
            if (VariedadPicker.SelectedItem is not Variedad variedad)
            {
                await DisplayAlertAsync("Validación", "Selecciona una variedad.", "OK");
                return null;
            }

            string bloque = BloqueEntry.Text?.Trim() ?? string.Empty;
            string cosechador = CosechadorEntry.Text?.Trim() ?? string.Empty;

            if (!double.TryParse(
                    LongitudEntry.Text?.Trim().Replace(',', '.'),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out double longitud))
            {
                await DisplayAlertAsync("Validación", "Ingresa una longitud numérica válida en cm.", "OK");
                return null;
            }

            bool rechazado = RechazadoSwitch.IsToggled;
            string causa = CausaEntry.Text?.Trim() ?? string.Empty;

            return new Bonche
            {
                Id = _boncheId,
                CajaId = _cajaId,
                VariedadId = variedad.Id,
                Bloque = bloque,
                Cosechador = cosechador,
                LongitudCm = longitud,
                Tallos = FloriculturaDb.CalcularTallos(longitud),
                Rechazado = rechazado,
                CausaRechazo = causa
            };
        }

        private async void cmdGuardar_Clicked(object? sender, EventArgs e)
        {
            Bonche? bonche = await LeerBoncheDesdeFormularioAsync();
            if (bonche is null)
                return;

            (bool ok, string msg) = _db.InsertarBonche(bonche);
            await DisplayAlertAsync(ok ? "Éxito" : "Validación", msg, "OK");
            if (ok)
                await Navigation.PopAsync();
        }

        private async void cmdActualizar_Clicked(object? sender, EventArgs e)
        {
            Bonche? bonche = await LeerBoncheDesdeFormularioAsync();
            if (bonche is null)
                return;

            (bool ok, string msg) = _db.ActualizarBonche(bonche);
            await DisplayAlertAsync(ok ? "Éxito" : "Validación", msg, "OK");
            if (ok)
                await Navigation.PopAsync();
        }

        private async void cmdBorrar_Clicked(object? sender, EventArgs e)
        {
            (bool ok, string msg) = _db.EliminarBonche(_boncheId, _cajaId);
            await DisplayAlertAsync(ok ? "Éxito" : "Aviso", msg, "OK");
            if (ok)
                await Navigation.PopAsync();
        }

        private async void cmdCancelar_Clicked(object? sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
