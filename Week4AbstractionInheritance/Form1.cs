namespace Week4AbstractionInheritance
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Vehicle v = new Vehicle();
            Car c = new Car();
            Toyota t = new Toyota();
            Prius p = new Prius();

            label1.Text = v.getInfo();
            label2.Text = c.getInfo();
            label3.Text = t.getInfo();
            label4.Text = p.getInfo();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
