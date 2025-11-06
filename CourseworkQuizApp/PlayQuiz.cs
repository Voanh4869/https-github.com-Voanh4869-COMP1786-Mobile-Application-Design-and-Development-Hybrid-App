using System.Windows.Forms;
using static CourseworkQuizApp.Question;
using System.Drawing;

namespace CourseworkQuizApp
{
    public partial class PlayQuiz : Form
    {
        private List<Question> questions;
        private int currentIndex = 0;
        private int score = 0;
        private string playerName;
        private DateTime startTime;
        public PlayQuiz(string playerName)
        {
            InitializeComponent();
            this.playerName = playerName;
            questions = new List<Question>();
            InitQuestions();
            Load += Form1_Load;
        }

        public PlayQuiz(string playerName, List<Question> customQuestions)
        {
            InitializeComponent();
            this.playerName = playerName;
            questions = customQuestions; // Load from CreateQuiz
            Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            GroupMC.Visible = false;
            GroupTF.Visible = false;
            tbAnswer.Visible = false;
            MessageBox.Show($"Welcome {playerName}, good luck!", "Quiz Start");
            lblAnswer.Location = new Point(5, 152);
            tbAnswer.Location = new Point(5, 185);
            GroupTF.Location = new Point(15, 152);
            ShowQuestion();
            startTime = DateTime.Now; // Record the start time of the quiz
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
                    Text = "Who was the first president of the United States?",
                    Type = QuestionType.ShortAnswer,
                    CorrectAnswer = "George Washington",
                    AcceptableAnswers = new List<string> { "George Washington", "Washington" }
                }
            };
        }

        private void ShowQuestion()
        {
            var q = questions[currentIndex];

            // Show the question in the RichTextBox
            tbQuestion.Text = $"Q{currentIndex + 1}: {q.Text}";

            // Hide all answer inputs
            GroupMC.Visible = false;
            GroupTF.Visible = false;
            tbAnswer.Visible = false;
            lblAnswer.Visible = false;

            // Clear all answers
            radioA.Checked = radioB.Checked = radioC.Checked = radioD.Checked = false;
            radioTrue.Checked = radioFalse.Checked = false;
            tbAnswer.Text = "";

            // Show only relevant input based on question type
            if (q.Type == QuestionType.MultipleChoice && q.Options?.Count >= 4)
            {
                GroupMC.Visible = true;
                radioA.Text = q.Options[0];
                radioB.Text = q.Options[1];
                radioC.Text = q.Options[2];
                radioD.Text = q.Options[3];
            }
            else if (q.Type == QuestionType.TrueFalse)
            {
                GroupTF.Visible = true;
            }
            else if (q.Type == QuestionType.ShortAnswer)
            {
                lblAnswer.Visible = true;
                tbAnswer.Visible = true;
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            var q = questions[currentIndex];
            string userAnswer = "";

            // Get user's selected answer
            if (q.Type == QuestionType.MultipleChoice)
            {
                if (radioA.Checked) userAnswer = radioA.Text;
                else if (radioB.Checked) userAnswer = radioB.Text;
                else if (radioC.Checked) userAnswer = radioC.Text;
                else if (radioD.Checked) userAnswer = radioD.Text;
            }
            else if (q.Type == QuestionType.TrueFalse)
            {
                if (radioTrue.Checked) userAnswer = "True";
                else if (radioFalse.Checked) userAnswer = "False";
            }
            else if (q.Type == QuestionType.ShortAnswer)
            {
                userAnswer = tbAnswer.Text.Trim();
            }
            // Store result
            q.UserAnswer = userAnswer;
            q.IsCorrect = q.Type == QuestionType.ShortAnswer
                ? q.AcceptableAnswers?.Any(ans => ans.Equals(userAnswer, StringComparison.OrdinalIgnoreCase)) ?? false
                : userAnswer.Equals(q.CorrectAnswer, StringComparison.OrdinalIgnoreCase);

            if (q.IsCorrect) score++;

            // Move to next question
            currentIndex++;
            if (currentIndex < questions.Count)
            {
                ShowQuestion();
            }
            else
            {
                var timeSpent = DateTime.Now - startTime;

                // Pass the score, time, and all questions to the ResultForm
                var resultForm = new ResultPage(score, questions, timeSpent, playerName);
                resultForm.Show();
                this.Hide(); // hide quiz form
            }
        }

        private void radioFalse_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
