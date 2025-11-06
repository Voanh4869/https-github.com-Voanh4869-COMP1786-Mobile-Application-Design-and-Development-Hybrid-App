namespace WinFormsApp2
{
    public partial class Form1 : Form
    { 
        int count;

        public Form1()
        {
            count = 0;
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            count++;
            pictureBox1.Visible = !pictureBox1.Visible;
            label1.Text = "you clicked the button " + count + " times";
            //notice that, by adding a string and a integer wariable, we get a //bigger string

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
