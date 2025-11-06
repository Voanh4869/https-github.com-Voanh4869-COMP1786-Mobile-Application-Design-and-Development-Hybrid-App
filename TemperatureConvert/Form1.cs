namespace TemperatureConvert
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double inputTemp;

            // Try parsing the input temperature
            if (double.TryParse(tbTemperature.Text, out inputTemp))
            {
                double result;

                if (rbtnFtoC.Checked)
                {
                    // Fahrenheit to Celsius
                    result = (inputTemp - 32) * 5 / 9;
                    lblResult.Text = $"Result: {result:F2} °C";
                }
                else if (rbtnCtoF.Checked)
                {
                    // Celsius to Fahrenheit
                    result = (inputTemp * 9 / 5) + 32;
                    lblResult.Text = $"Result: {result:F2} °F";
                }
                else
                {
                    lblResult.Text = "Please select a conversion type.";
                }
            }
            else
            {
                lblResult.Text = "Please enter a valid number.";
            }
        }
    }
}
