namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AreYouReady = true; //When the user clicks the button, the user is ready
            lblReady.Text = "You are ready";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int temperature;
            if (int.TryParse(tbTemperature.Text, out temperature))
            {
                if (temperature < 0)
                {
                    lblAdvice.Text = "My advice is: It's freezing! Wear a coat.";
                }
                else if (temperature >= 0 && temperature <= 20)
                {
                    lblAdvice.Text = "My advice is: It's chilly! Wear a sweater.";
                }
                else if (temperature > 20 && temperature <= 35)
                {
                    lblAdvice.Text = "My advice is: It's warm! Wear a t-shirt.";
                }
                else
                {
                    lblAdvice.Text = "My advice is: It's hot! Stay hydrated.";
                }
                switch (temperature)
                {
                    case 15:
                        lblAdvice.Text = "My advice is: It's a nice day! Enjoy it.";
                        break;
                    case 28:
                        lblAdvice.Text = "My advice is: It's a bit warm! Stay cool.";
                        break;
                    case 35:
                        lblAdvice.Text = "My advice is: It's getting very hot! Stay indoors.";
                        break;
                }
            }
            else
            {
                lblAdvice.Text = "Please enter a valid integer temperature.";
            }
        }


        private void tbTemperature_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCalculateAge_Click(object sender, EventArgs e)
        {
            int BirthYear;
            int age;
            BirthYear = int.Parse(tbBirthYear.Text);

            age = calculateAge(BirthYear);
            lblAge.Text = "Your age is: " + age.ToString();
        }
        private int calculateAge(int BirthYear)
        {
            return 2025 - BirthYear;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
