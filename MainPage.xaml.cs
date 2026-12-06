 	using System.Globalization;

 namespace MiPrimeraApp;

public partial class MainPage : ContentPage{
    public MainPage()
	{
		InitializeComponent();
		entNombre.Text="";
	}

	void OnOrdenar (object? sender, EventArgs e){
		if(entNombre.Text == "")
		{
			lbResumen.Text = "¡Se requiere del nombre del cliente!";
			lbResumen.Focus();
			return;
		}

		string tamaño = "Mediana";
		int total = 150;
		
		if(rdbChica.IsChecked){
			tamaño = "Chica";
			total = 80;
		}
		if(rdbGrande.IsChecked){
			tamaño = "Grande";
			total = 200;
		}
		
		var extras = new List<string>();
		if(chkJamon.IsChecked) extras.Add("Jamon");
		if(chkPepperoni.IsChecked) extras.Add("Pepperoni");
		if(chkChampinones.IsChecked) extras.Add("Champinones");
		if(chkCebolla.IsChecked) extras.Add("Cebolla");
		if(chkChorizo.IsChecked) extras.Add("Chorizo");
		if(chkExtraQueso.IsChecked) extras.Add("Extra queso");
		if(chkTocino.IsChecked) extras.Add("Tocino");
		if(chkCarnibora.IsChecked) extras.Add("Estilo Carnibora");
		if(chkAceitunas.IsChecked) extras.Add("Aceituna");
		if(chkChile.IsChecked) extras.Add("Chile");
	
		if(pckEntrega.SelectedIndex == 1) total += 30;

		total += extras.Count*10;
		lbResumen.Text = $"Cliente: {entNombre.Text}\nOrden: pizza {tamaño}";
		
		lbResumen.Text += (extras.Count>0)
		?$" con {string.Join(", ",extras)}.\n\nCosto ingredientes extra: ${extras.Count * 10}"
		:"\n";	

		if (pckEntrega.SelectedIndex == 1) lbResumen.Text += "\nCosto envio: $30";
		lbResumen.Text +=  $"\nCosto total: ${total}";
	}

    private void OnBorrar(object sender, EventArgs e)
    {
		entNombre.Text="";
		rdbMediana.IsChecked = true;
		chkJamon.IsChecked = false;
		chkPepperoni.IsChecked = false;
		chkChampinones.IsChecked = false;
		chkCebolla.IsChecked = false;
		chkChorizo.IsChecked = false;
		chkChile.IsChecked = false;
		chkExtraQueso.IsChecked = false;
		chkTocino.IsChecked = false;
		chkAceitunas.IsChecked = false;
		chkCarnibora.IsChecked = false;
		lbResumen.Text = "";
		pckEntrega.SelectedIndex = 0;
    }	

	

    
}
	
