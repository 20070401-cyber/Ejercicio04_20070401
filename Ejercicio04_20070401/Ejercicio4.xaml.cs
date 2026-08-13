namespace Ejercicio04_20070401;

public partial class Ejercicio4 : ContentPage
{
    public Ejercicio4()
    {
        InitializeComponent();
    }
    private async void Button_Clicked(object? sender, EventArgs e)
    { 
        if (!string.IsNullOrEmpty(entryNumero?.Text))
        {
            if (int.TryParse(entryNumero.Text, out int numero))
            {
                if (numero > 0)
                {
                 
                    double cuadrado = Math.Pow(numero, 2);
                    double cubo = Math.Pow(numero, 3);

                    entryCuadrado.Text = cuadrado.ToString();
                    entryCubo.Text = cubo.ToString();
                }
                else
                {
                    await DisplayAlertAsync("Error", "El número debe ser entero positivo (mayor que 0)", "OK");
                }
            }
            else
            {
                await DisplayAlertAsync("Error", "Introduce un número entero válido", "OK");
            }
        }
        else
        {
            await DisplayAlertAsync("Error", "Introduce el número", "OK");
        }
    }
}