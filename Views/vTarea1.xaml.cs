namespace dHurtadoT1.Views;

public partial class vTarea1 : ContentPage
{
	public vTarea1()
	{
		InitializeComponent();
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
        
        if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
            string.IsNullOrWhiteSpace(txtApellido.Text) ||
            string.IsNullOrWhiteSpace(txtEdad.Text) ||
            string.IsNullOrWhiteSpace(txtSalario.Text))
        {
            await DisplayAlert("Error", " Complete todos los campos antes de continuar.", "OK");
            return;
        }

        
        if (!int.TryParse(txtEdad.Text, out int edad))
        {
            await DisplayAlert("Error", "La edad debe ser un número entero válido.", "OK");
            return;
        }

        if (!double.TryParse(txtSalario.Text, out double salario))
        {
            await DisplayAlert("Error", "El salario debe ser un número válido.", "OK");
            return;
        }

        
        double aporte = salario * 0.0945;

        
        string mensaje = $"Bienvenido {txtNombre.Text} {txtApellido.Text}\n" +
                         $"Tienes {edad} años\n" +
                         $"Tu aporte mensual es {aporte:C2}\n\n";

        await DisplayAlert("Resultado del cálculo", mensaje, "Aceptar");
    }
}

    
