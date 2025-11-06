using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CourseworkQuizApp
{
    public partial class StartPage : Form
    {
        public StartPage()
        {
            InitializeComponent();

        }

        public void SetPlayerName(string name)
        {
            tbUsername.Text = name;
        }


        private void btnStart_Click(object sender, EventArgs e)
        {
            string playerName = tbUsername.Text.Trim();

            if (string.IsNullOrEmpty(playerName))
            {
                MessageBox.Show("Please enter your name.");
                return;
            }

            PlayQuiz quizForm = new PlayQuiz(playerName);
            quizForm.Show();
            this.Hide(); // Hide welcome form
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string playerName = tbUsername.Text.Trim();

            if (string.IsNullOrEmpty(playerName))
            {
                MessageBox.Show("Please enter your name.");
                return;
            }

            CreateQuiz createQuiz = new CreateQuiz(playerName);
            createQuiz.Show();
            this.Hide(); // Hide welcome form

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
