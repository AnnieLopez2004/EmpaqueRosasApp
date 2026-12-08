using EmpaqueRosasApp.Data;
using EmpaqueRosasApp.Models;

namespace EmpaqueRosasApp;

public partial class CajaDetallePage : ContentPage
{
    Cajas cajas;
    Bonches bonches;
    int cajaId;
    Caja caja;

    public CajaDetallePage(int id)
    {
        InitializeComponent();
        cajas = new Cajas("rosas.db");
        bonches = new Bonches("rosas.db");
        cajaId = id;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarCaja();
    }

    private void CargarCaja()
    {
        caja = cajas.LeerPorId(cajaId);
        List<Bonche> lista = bonches.LeerPorCaja(cajaId);

        lblTitulo.Text = "Caja " + caja.CodigoEtiqueta + " (" + caja.TipoCaja + ")";
        lblCliente.Text = "Cliente: " + caja.Cliente;
        lblEstado.Text = "Estado: " + caja.EstadoTexto;
        lblEstado.TextColor = caja.EstadoColor;

        if (!string.IsNullOrWhiteSpace(caja.MotivoReapertura))
            lblMotivo.Text = "Último motivo de reapertura: " + caja.MotivoReapertura;
        else
            lblMotivo.Text = "";

        // Resumen: solo cuentan los bonches que no están rechazados
        List<Bonche> aprobados = lista.Where(b => !b.Rechazado).ToList();
        List<string> nombres = aprobados.Select(b => b.VariedadNombre).Distinct().ToList();

        lblBonches.Text = aprobados.Count + " / " + caja.MaximoBonches;
        lblTallos.Text = aprobados.Sum(b => b.Tallos).ToString();
        lblVariedades.Text = nombres.Count.ToString();
        lblNombresVariedades.Text = string.Join(", ", nombres);

        int rechazados = lista.Count - aprobados.Count;
        lblLista.Text = "Bonches de la caja (" + lista.Count + ", rechazados: " + rechazados + ")";
        BonchesCollectionView.ItemsSource = lista;

        bool cerrada = caja.Estado == "Cerrada";
        cmdAgregar.IsVisible = !cerrada;
        cmdCerrar.IsVisible = !cerrada;
        cmdReabrir.IsVisible = cerrada;
    }

    private async void cmdAgregar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new BonchePage(caja, null));
    }

    private async void BonchesCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Bonche bonche = (Bonche)e.CurrentSelection.FirstOrDefault();
        if (bonche == null)
            return;

        BonchesCollectionView.SelectedItem = null;

        if (caja.Estado == "Cerrada")
        {
            await DisplayAlertAsync("Aviso", "La caja está cerrada. Reábrala para poder editarla", "OK");
            return;
        }

        await Navigation.PushAsync(new BonchePage(caja, bonche));
    }

    private async void cmdCerrar_Clicked(object sender, EventArgs e)
    {
        try
        {
            List<Bonche> lista = bonches.LeerPorCaja(cajaId);

            if (lista.Count == 0)
            {
                await DisplayAlertAsync("Aviso", "No se puede cerrar una caja vacía", "OK");
                return;
            }

            if (lista.Count(b => !b.Rechazado) == 0)
            {
                await DisplayAlertAsync("Aviso", "No se puede cerrar una caja que solo tiene bonches rechazados", "OK");
                return;
            }

            bool respuesta = await DisplayAlertAsync("Confirmar", "¿Desea cerrar la caja? Ya no se podrá editar", "Sí", "No");
            if (!respuesta)
                return;

            caja.Estado = "Cerrada";
            caja.FechaCierre = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            cajas.Actualizar(caja);
            CargarCaja();
            await DisplayAlertAsync("Éxito", "Caja cerrada", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "No se pudo cerrar la caja. " + ex.Message, "OK");
        }
    }

    private async void cmdReabrir_Clicked(object sender, EventArgs e)
    {
        try
        {
            string motivo = await DisplayPromptAsync("Reabrir caja", "Indique el motivo de la reapertura:",
                "Reabrir", "Cancelar", "Ej: Cambio de pedido del cliente", 100);

            if (motivo == null)
                return;

            if (string.IsNullOrWhiteSpace(motivo))
            {
                await DisplayAlertAsync("Aviso", "El motivo es obligatorio para reabrir la caja", "OK");
                return;
            }

            caja.Estado = "Armando";
            caja.FechaCierre = null;
            caja.MotivoReapertura = motivo.Trim();
            cajas.Actualizar(caja);
            CargarCaja();
            await DisplayAlertAsync("Éxito", "Caja reabierta", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "No se pudo reabrir la caja. " + ex.Message, "OK");
        }
    }

    private void cmdVolver_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}
