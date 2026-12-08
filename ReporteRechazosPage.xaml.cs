using EmpaqueRosasApp.Data;
using EmpaqueRosasApp.Models;

namespace EmpaqueRosasApp;

public partial class ReporteRechazosPage : ContentPage
{
    Bonches bonches;

    public ReporteRechazosPage()
    {
        InitializeComponent();
        bonches = new Bonches("rosas.db");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        List<Bonche> lista = bonches.LeerRechazados();
        lblTotal.Text = lista.Count.ToString();
        lblTallos.Text = lista.Sum(b => b.Tallos).ToString();
        lblVacio.IsVisible = lista.Count == 0;
        RechazosCollectionView.ItemsSource = lista;
    }

    private void cmdVolver_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}
