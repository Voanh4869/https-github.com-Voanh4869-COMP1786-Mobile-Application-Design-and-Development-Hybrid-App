namespace Week3Dog
{
    public partial class Form1 : Form
    {
        Dog myDog;
        public Form1()
        {
            InitializeComponent();
            myDog = new Dog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = myDog.bark();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            myDog.setBreed("Toyota");
            myDog.setSpeech("Woof Woof! I am a " + myDog.getBreed() + " dog.");
            label2.Text = myDog.talk();

        }
    }
}
