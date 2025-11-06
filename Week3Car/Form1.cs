namespace Week3Car
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Car myCar = new Car();
            myCar.brand = "Toyota";
            myCar.currentSpeed = 80; // miles per hour
            myCar.colour = 1; // Assuming 1 represents a color
            myCar.currentGear = 3; // Assuming 3 is a valid gear
            label1.Text = $" This is my car. Its brand is {myCar.brand}, Speed: {myCar.currentSpeed} mph, Colour: {myCar.colour}, Gear: {myCar.currentGear}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int registrationNumber = rnd.Next(10000, 99999); // Generates a 5-digit number
            Car myNewCar = new Car(registrationNumber);
            label1.Text = $"I have registered my new car with registration number: {myNewCar.registrationNumber}";
        }
    }
}
