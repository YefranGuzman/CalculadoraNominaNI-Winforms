namespace CalculadoraNominaNI
{
    public partial class Form1 : Form // Clase principal del formulario
    {
        public Form1() // Constructor del formulario
        {
            InitializeComponent(); // Método que inicializa los componentes del formulario, como botones, etiquetas, etc. Es generado automáticamente por el diseñador de Visual Studio.
        }

        private void button1_Click(object sender, EventArgs e)// Evento del botón para calcular la nómina    
        {
            if (decimal.TryParse(textBox1.Text, out decimal bruto))// Validar que el salario bruto sea un número decimal
            {
                // 1. INSS (7%)
                decimal inss = bruto * 0.07m;

                // 2. Monto gravable mensual y anual
                decimal gravableMensual = bruto - inss; // Salario bruto menos INSS para obtener el monto gravable mensual
                decimal gravableAnual = gravableMensual * 12; // Multiplicar el monto gravable mensual por 12 para obtener el monto gravable anual, que se usará para calcular el IR anual según la tabla progresiva

                decimal irAnual = 0;

                // 3. Tabla Progresiva de Nicaragua
                if (gravableAnual > 500000)
                    irAnual = ((gravableAnual - 500000) * 0.30m) + 82500;
                else if (gravableAnual > 350000)
                    irAnual = ((gravableAnual - 350000) * 0.25m) + 45000;
                else if (gravableAnual > 200000)
                    irAnual = ((gravableAnual - 200000) * 0.20m) + 15000;
                else if (gravableAnual > 100000)
                    irAnual = (gravableAnual - 100000) * 0.15m;
                else
                    irAnual = 0; // Exento

                // 4. Mensualizar el IR
                decimal irMensual = irAnual / 12;// Mensualizar el IR
                decimal neto = gravableMensual - irMensual; // Calcular el salario neto mensual

                // 5. Mostrar (Usa los nombres de tus labels de la derecha)
                label1.Text = inss.ToString("N2"); //devuelve el monto de inss, el N2 Significa que se formateará como número con 2 decimales
                label2.Text = irMensual.ToString("N2"); //devuelve el monto de ir mensual, el N2 Significa que se formateará como número con 2 decimales
                label3.Text = neto.ToString("N2"); //devuelve el monto neto, el N2 Significa que se formateará como número con 2 decimales
            }
        }
    }
}