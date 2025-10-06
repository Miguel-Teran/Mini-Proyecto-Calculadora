using System.Linq.Expressions;

namespace IMC
{
    public partial class MainPage : ContentPage
    {
        double peso, altura, calculo;
        
        public MainPage()
        {
            InitializeComponent();
        }

        private void btnCalcular_Clicked(object sender, EventArgs e)
        {
            peso = Convert.ToDouble(Peso.Text);
            altura = Convert.ToDouble(Altura.Text);
            try
            {  
                calculo = peso / (altura * altura);

                if (calculo < 18.5)
                {
                    lblResultado.Text = $"Tu IMC es {calculo}, usted tienen peso bajo";
                }
                else
                {
                    if (calculo >= 18.5 && calculo <= 24.9)
                    {
                        lblResultado.Text = $"Tu IMC es {calculo}, usted tiene peso normal";
                    }
                    else
                    {
                        if (calculo >= 25 && calculo <= 29.9)
                        {
                            lblResultado.Text = $"Tu IMCU es {calculo}, usted tiene sobrepeso";
                        }
                        else
                        {
                            if (calculo >= 30 && calculo <= 34.9)
                            {
                                lblResultado.Text = $"Tu IMCUes {calculo}, usted tiene obesidad";
                            }
                        }
                    }
                }
            }
            catch (DivideByZeroException)
            {
                lblResultado.Text = "Ingrese una altura mayor a cero";
            }
           
        }
    }

}
