namespace Lecture5Exercise
{
    public partial class Form1 : Form
    {
        Semester sem;

        Person[] People = new Person[10]; // Array to hold Person objects
        List<Person> personList = new List<Person>(); // List to hold Person objects
        int personCount = 0; // Counter for the number of Person objects
        public Form1()
        {
            InitializeComponent();

            for (int i = 0; i < 10; i++)
            {
                People[i] = new Person(); // Initialize each Person object
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Season s = Season.Summer;
            switch (cbSeason.SelectedIndex)
            {
                case 0:
                    s = Season.Summer;
                    break;
                case 1:
                    s = Season.Spring;
                    break;
                case 2:
                    s = Season.Fall;
                    break;
                case 3:
                    s = Season.Winter;
                    break;
            }
            sem = new Semester(dateTimePicker1.Value, int.Parse(tbDuration.Text), s);
            message.Text = "a new semester has been created: "
                            + "start Date: " + sem.startDate.ToString() + " "
                            + "duration: " + sem.duration + " " + "week "
                            + "Season: " + sem.season.ToString() + " ";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            People[personCount].setFirstName(textBox1.Text);
            People[personCount].setLastName(textBox2.Text);
            label9.Text = "Person " + (personCount + 1) + " added: "
                            + People[personCount].getFirstName() + " "
                            + People[personCount].getLastName();
            personCount++; // Increment the count after adding a person
        }

        private void button3_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = ""; // Clear the rich text box
            for (int i = 0; i < personCount; i++)
            {
                richTextBox1.AppendText("Person " + (i + 1) + ": "
                                        + People[i].getFirstName() + " "
                                        + People[i].getLastName() + Environment.NewLine);
            } // Display all added persons
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Person p = new Person();
            p.setFirstName(textBox4.Text);
            p.setLastName(textBox3.Text);
            personList.Add(p); // Add the new Person object to the list
            label13.Text = "Person added to list: "
                            + p.getFirstName() + " "
                            + p.getLastName();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            richTextBox2.Text = ""; // Clear the rich text box
            foreach (Person p in personList)
            {
                richTextBox2.AppendText("Person: "
                                        + p.getFirstName() + " "
                                        + p.getLastName() + Environment.NewLine);
            } // Display all persons in the list
        }
    }
}
