namespace MiPrimeraApp;

public partial class MainPage : ContentPage
{
	string Nombre = "";
	public MainPage()
	{
		InitializeComponent();
	}

	private void BTNSALUDAR(object? sender, EventArgs e)
	{
		if (Nombre != "" )
		{
			SaludarLabel.Text = "¡Holaaa " + Nombre +"😊!";
		}
		else
		{
			SaludarLabel.Text = "¡Escribe tu nombree! 😢";
		}
	}
}
