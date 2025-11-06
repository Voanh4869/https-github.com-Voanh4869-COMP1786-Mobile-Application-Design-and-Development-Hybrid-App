using System.ComponentModel;
using static CourseworkQuiz.Question;

namespace CourseworkQuiz
{
    public partial class Form1 : Form
    {
        private List<Question> questions;
        private int currentIndex = 0;
        private int score = 0;
        private string playerName;
        public Form1(string playerName)
        {
            InitializeComponent();
            this.playerName = playerName;
            questions = new List<Question>();
            InitQuestions();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show($"Welcome {playerName}, good luck!", "Quiz Start");
            ShowQuestion();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void InitQuestions()
        {
            questions = new List<Question>
            {
                new Question
                {
                    Text = "What is the capital of France?",
                    Type = QuestionType.MultipleChoice,
                    Options = new List<string> { "Berlin", "Madrid", "Paris", "London" },
                    CorrectAnswer = "Paris"
                },
                new Question
                {
                    Text = "The Sun is a star.",
                    Type = QuestionType.TrueFalse,
                    CorrectAnswer = "True"
                },
                new Question
                {
                    Text = "Who wrote 'To be, or not to be'?",
                    Type = QuestionType.ShortAnswer,
                    CorrectAnswer = "Shakespeare"
                }
            };
        }

        private void ShowQuestion()
        {
            if (currentIndex < questions.Count)
            {
                var question = questions[currentIndex];
                lblQuestion.Text = question.Text;
                richTextBox1.Text = question.Text;
                GroupMC.Visible = question.Type == QuestionType.MultipleChoice;
                GroupTF.Visible = question.Type == QuestionType.TrueFalse;
                if (question.Type == QuestionType.MultipleChoice)
                {
                    radioA.Text = question.Options[0];
                    radioB.Text = question.Options[1];
                    radioC.Text = question.Options[2];
                    radioD.Text = question.Options[3];
                }
            }
            else
            {
                MessageBox.Show($"Quiz completed! Your score: {score}/{questions.Count}");
                this.Close();
            }
        }

        private void radioA_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            var question = questions[currentIndex];
            string selectedAnswer = "";
            if (question.Type == QuestionType.MultipleChoice)
            {
                if (radioA.Checked) selectedAnswer = radioA.Text;
                else if (radioB.Checked) selectedAnswer = radioB.Text;
                else if (radioC.Checked) selectedAnswer = radioC.Text;
                else if (radioD.Checked) selectedAnswer = radioD.Text;
            }
            else if (question.Type == QuestionType.TrueFalse)
            {
                if (radioTrue.Checked) selectedAnswer = "True";
                else if (radioFalse.Checked) selectedAnswer = "False";
            }
            else if (question.Type == QuestionType.ShortAnswer)
            {
                selectedAnswer = richTextBox1.Text.Trim();
            }
            if (selectedAnswer.Equals(question.CorrectAnswer, StringComparison.OrdinalIgnoreCase))
            {
                score++;
                MessageBox.Show("Correct!");
            }
            else
            {
                MessageBox.Show($"Incorrect! The correct answer is: {question.CorrectAnswer}");
            }
            currentIndex++;
            ShowQuestion();
        }
    }
}

