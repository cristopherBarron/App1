 	using System.Globalization;

 namespace MiPrimeraApp;

public partial class MainPage : ContentPage{
    public MainPage()
    {
        InitializeComponent();
    }
	

    private void btnConvertir_Clicked(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(TxtValorOrigen.Text))
        {
            TxtResultado.Text = string.Empty;
            return;
        }

        string textoNormalizado = TxtValorOrigen.Text.Replace(',', '.').Trim();
 
        if (!double.TryParse(textoNormalizado, NumberStyles.Float, CultureInfo.InvariantCulture, out double valor))
        {
            TxtResultado.Text = "Entrada inválida";
            return;
        }

        
        double resultado = RBc.IsChecked 
            ? (valor - 32.0) * 5.0 / 9.0
            : (valor * 9.0 / 5.0) + 32.0;


        TxtResultado.Text = resultado.ToString("0.##", CultureInfo.InvariantCulture);
	}

    private void RBf_CheckedChanged(object sender, CheckedChangedEventArgs e)
	{
		TxtResultado.Text = "0";	
	}

    private void RBc_CheckedChanged(object sender, CheckedChangedEventArgs e)
	{
		TxtResultado.Text = "0";			
	}
}
	
