namespace MiPrimeraApp;

public partial class MainPage : ContentPage
{

		public MainPage()=>InitializeComponent();

	private void BTNSALUDAR(object? sender, EventArgs e)
	{
		string Nombre = NombreEntry.Text;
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
