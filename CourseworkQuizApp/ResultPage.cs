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
    public partial class ResultPage : Form
    {
        private List<Question> questions;
        private int score;
        private TimeSpan timeSpent;
        private string playerName;
        public ResultPage(int score, List<Question> questions, TimeSpan timeSpent, string playerName)
        {
            InitializeComponent();
            this.questions = questions;
            this.score = score;
            this.timeSpent = timeSpent;
            this.playerName = playerName;
            Load += ResultPage_Load;
        }

        private void ResultPage_Load(object? sender, EventArgs e)
        {
            double percentage = ((double)score / questions.Count) * 100;
            lblScore.Text = $"Your score: {score} / {questions.Count} ({percentage:F1}%)";
            lblTime.Text = $"Time spent: {timeSpent.Minutes} minutes {timeSpent.Seconds} seconds";

            // Center lblScore horizontally
            lblScore.Left = (this.ClientSize.Width - lblScore.Width) / 2;

            // Place lblTime directly below and center it too
            lblTime.Top = lblScore.Bottom + 10;
            lblTime.Left = (this.ClientSize.Width - lblTime.Width) / 2;


            dgvAnswers.Visible = false;
            dgvAnswers.Size = new Size(0, 0);
            // Show table questions
            dgvAnswers.ColumnCount = 5;
            dgvAnswers.Columns[0].Name = "Question";
            dgvAnswers.Columns[1].Name = "Your Answer";
            dgvAnswers.Columns[2].Name = "Correct Answer";
            dgvAnswers.Columns[3].Name = "Acceptable Answers";
            dgvAnswers.Columns[4].Name = "Result";


            dgvAnswers.Columns[0].Width = 300; // Question
            dgvAnswers.Columns[1].Width = 100; // Your Answer
            dgvAnswers.Columns[2].Width = 100; // Correct Answer
            dgvAnswers.Columns[3].Width = 160; // Acceptable Answers
            dgvAnswers.Columns[4].Width = 90;  // Result

            // Enable text wrapping and row auto-height
            dgvAnswers.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvAnswers.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnShowAnswer_Click(object sender, EventArgs e)
        {
            if (!dgvAnswers.Visible)
            {
                dgvAnswers.Rows.Clear(); // clear any existing rows

                foreach (var q in questions)
                {
                    string result = q.IsCorrect ? "✔ Correct" : "✘ Incorrect";
                    string acceptable = q.AcceptableAnswers != null ? string.Join(", ", q.AcceptableAnswers) : "-";
                    dgvAnswers.Rows.Add(q.Text, q.UserAnswer, q.CorrectAnswer, acceptable, result);

                }

                dgvAnswers.Size = new Size(700, 220); // or whatever fits
                dgvAnswers.Visible = true;
                dgvAnswers.BringToFront();
                btnShowAnswer.Text = "Hide Answers"; // toggle label
            }
            else
            {
                dgvAnswers.Visible = false;
                btnShowAnswer.Text = "Show Answers"; // toggle label
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            var newQuiz = new PlayQuiz(playerName); // Pass player name if stored
            newQuiz.Show();
            this.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblTime_Click(object sender, EventArgs e)
        {

        }
    }
}
