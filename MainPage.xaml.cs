using System.Globalization;

namespace MiPrimeraApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        entNombre.Text = "";
    }

    private void OnSaludar(object sender, EventArgs e)
    {
        if (entNombre.Text != "")
            lblResultado.Text = $"Hola, {entNombre.Text}.";
        else
            lblResultado.Text = "Escribe un nombre";
    }

}

