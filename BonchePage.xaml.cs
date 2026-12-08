using EmpaqueRosasApp.Data;
using EmpaqueRosasApp.Models;

namespace EmpaqueRosasApp;

public partial class BonchePage : ContentPage
{
    Variedades variedades;
    Bonches bonches;
    List<Variedad> listaVariedades;
    Caja caja;
    Bonche bonche;

    public BonchePage(Caja cajaActual, Bonche boncheEditar)
    {
        InitializeComponent();
        variedades = new Variedades("rosas.db");
        bonches = new Bonches("rosas.db");
        caja = cajaActual;
        bonche = boncheEditar;

        listaVariedades = variedades.Leer();
        VariedadPicker.ItemsSource = listaVariedades;
        lblCaja.Text = "Caja " + caja.CodigoEtiqueta + " (" + caja.TipoCaja + ") - " + caja.Cliente;

        if (bonche == null)
        {
            lblTitulo.Text = "Nuevo bonche";
            cmdEliminar.IsVisible = false;
            lblTallos.Text = "-";
        }
        else
        {
            lblTitulo.Text = "Editar bonche";
            MostrarBonche();
        }

        MostrarCausa();
    }

    private void MostrarBonche()
    {
        for (int i = 0; i < listaVariedades.Count; i++)
        {
            if (listaVariedades[i].Id == bonche.VariedadId)
                VariedadPicker.SelectedIndex = i;
        }
        BloqueEntry.Text = bonche.Bloque;
        CosechadorEntry.Text = bonche.Cosechador;
        LongitudEntry.Text = bonche.LongitudCm.ToString();
        RechazadoCheck.IsChecked = bonche.Rechazado;
        CausaEntry.Text = bonche.CausaRechazo;
    }

    private void MostrarCausa()
    {
        lblCausa.IsVisible = RechazadoCheck.IsChecked;
        CausaEntry.IsVisible = RechazadoCheck.IsChecked;
    }

    private void VariedadPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (VariedadPicker.SelectedIndex == -1)
        {
            lblRango.Text = "";
            return;
        }
        Variedad variedad = listaVariedades[VariedadPicker.SelectedIndex];
        lblRango.Text = "Longitud permitida: " + variedad.Rango;
    }

    private void LongitudEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (int.TryParse(LongitudEntry.Text, out int longitud) && longitud > 0)
            lblTallos.Text = Bonche.CalcularTallos(longitud).ToString();
        else
            lblTallos.Text = "-";
    }

    private void RechazadoCheck_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        MostrarCausa();
    }

    private string ValidarCampos()
    {
        if (VariedadPicker.SelectedIndex == -1)
            return "Seleccione una variedad";

        if (string.IsNullOrWhiteSpace(BloqueEntry.Text))
            return "Ingrese el bloque";

        if (string.IsNullOrWhiteSpace(CosechadorEntry.Text))
            return "Ingrese el nombre del cosechador";

        foreach (char letra in CosechadorEntry.Text.Trim())
        {
            if (!char.IsLetter(letra) && letra != ' ')
                return "El nombre del cosechador solo puede tener letras";
        }

        if (string.IsNullOrWhiteSpace(LongitudEntry.Text))
            return "Ingrese la longitud";

        if (!int.TryParse(LongitudEntry.Text, out int longitud))
            return "La longitud debe ser un número entero";

        // Regla: la longitud debe estar dentro del rango de la variedad
        Variedad variedad = listaVariedades[VariedadPicker.SelectedIndex];
        if (longitud < variedad.LongitudMinCm || longitud > variedad.LongitudMaxCm)
            return "La longitud para " + variedad.Nombre + " debe estar entre " + variedad.Rango;

        if (RechazadoCheck.IsChecked && string.IsNullOrWhiteSpace(CausaEntry.Text))
            return "Ingrese la causa del rechazo";

        // Regla: QB máximo 4 y HB máximo 8 (los rechazados no cuentan)
        if (!RechazadoCheck.IsChecked)
        {
            int aprobados = 0;
            foreach (Bonche b in bonches.LeerPorCaja(caja.Id))
            {
                if (!b.Rechazado && (bonche == null || b.Id != bonche.Id))
                    aprobados++;
            }

            if (aprobados >= caja.MaximoBonches)
                return "La caja " + caja.TipoCaja + " admite máximo " + caja.MaximoBonches + " bonches";
        }

        return "";
    }

    private async void cmdGuardar_Clicked(object sender, EventArgs e)
    {
        try
        {
            string error = ValidarCampos();
            if (error != "")
            {
                await DisplayAlertAsync("Aviso", error, "OK");
                return;
            }

            int longitud = int.Parse(LongitudEntry.Text);

            Bonche datos = new Bonche
            {
                CajaId = caja.Id,
                VariedadId = listaVariedades[VariedadPicker.SelectedIndex].Id,
                Bloque = BloqueEntry.Text.Trim().ToUpper(),
                Cosechador = CosechadorEntry.Text.Trim(),
                LongitudCm = longitud,
                Tallos = Bonche.CalcularTallos(longitud),
                Rechazado = RechazadoCheck.IsChecked,
                CausaRechazo = ""
            };

            if (datos.Rechazado)
                datos.CausaRechazo = CausaEntry.Text.Trim();

            if (bonche == null)
            {
                bonches.Insertar(datos);
                await DisplayAlertAsync("Éxito", "Bonche registrado", "OK");
            }
            else
            {
                datos.Id = bonche.Id;
                bonches.Actualizar(datos);
                await DisplayAlertAsync("Éxito", "Bonche modificado", "OK");
            }

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "No se pudo guardar el bonche. " + ex.Message, "OK");
        }
    }

    private async void cmdEliminar_Clicked(object sender, EventArgs e)
    {
        try
        {
            bool respuesta = await DisplayAlertAsync("Confirmar", "¿Seguro que desea eliminar este bonche?", "Sí", "No");
            if (!respuesta)
                return;

            bonches.Eliminar(bonche.Id);
            await DisplayAlertAsync("Éxito", "Bonche eliminado", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "No se pudo eliminar el bonche. " + ex.Message, "OK");
        }
    }

    private void cmdVolver_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}
