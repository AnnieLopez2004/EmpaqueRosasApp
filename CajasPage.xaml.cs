using EmpaqueRosasApp.Data;
using EmpaqueRosasApp.Models;

namespace EmpaqueRosasApp;

public partial class CajasPage : ContentPage
{
    Cajas cajas;
    Variedades variedades;

    public CajasPage()
    {
        InitializeComponent();
        variedades = new Variedades("rosas.db");
        cajas = new Cajas("rosas.db");
        new Bonches("rosas.db");

        // Catálogo inicial de variedades
        if (variedades.Leer().Count == 0)
        {
            variedades.Insertar(new Variedad { Nombre = "Freedom", Color = "Rojo", LongitudMinCm = 50, LongitudMaxCm = 90 });
            variedades.Insertar(new Variedad { Nombre = "Mondial", Color = "Blanco", LongitudMinCm = 50, LongitudMaxCm = 80 });
            variedades.Insertar(new Variedad { Nombre = "Explorer", Color = "Rojo", LongitudMinCm = 60, LongitudMaxCm = 100 });
            variedades.Insertar(new Variedad { Nombre = "Pink Floyd", Color = "Rosado", LongitudMinCm = 40, LongitudMaxCm = 70 });
            variedades.Insertar(new Variedad { Nombre = "Vendela", Color = "Crema", LongitudMinCm = 40, LongitudMaxCm = 80 });
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarCajas();
    }

    private void CargarCajas()
    {
        List<Caja> lista = cajas.Leer();
        lblLista.Text = "Lista de cajas (" + lista.Count + ")";
        CajasCollectionView.ItemsSource = lista;
    }

    private async void cmdCrear_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(ClienteEntry.Text))
            {
                await DisplayAlertAsync("Aviso", "Ingrese el cliente", "OK");
                return;
            }

            if (TipoPicker.SelectedIndex == -1)
            {
                await DisplayAlertAsync("Aviso", "Seleccione el tipo de caja", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(CodigoEntry.Text))
            {
                await DisplayAlertAsync("Aviso", "Ingrese el código de etiqueta", "OK");
                return;
            }

            if (cajas.LeerPorCodigo(CodigoEntry.Text.Trim()) != null)
            {
                await DisplayAlertAsync("Aviso", "Ya existe una caja con ese código", "OK");
                return;
            }

            Caja nueva = cajas.Insertar(new Caja
            {
                Cliente = ClienteEntry.Text.Trim(),
                TipoCaja = TipoPicker.SelectedItem.ToString(),
                CodigoEtiqueta = CodigoEntry.Text.Trim().ToUpper(),
                Estado = "Armando"
            });

            ClienteEntry.Text = "";
            CodigoEntry.Text = "";
            TipoPicker.SelectedIndex = -1;

            await DisplayAlertAsync("Éxito", "Caja registrada", "OK");
            await Navigation.PushAsync(new CajaDetallePage(nueva.Id));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "No se pudo registrar la caja. " + ex.Message, "OK");
        }
    }

    private void CajasCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Caja caja = (Caja)e.CurrentSelection.FirstOrDefault();
        if (caja != null)
        {
            CajasCollectionView.SelectedItem = null;
            Navigation.PushAsync(new CajaDetallePage(caja.Id));
        }
    }

    private void cmdReporte_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new ReporteRechazosPage());
    }
}
