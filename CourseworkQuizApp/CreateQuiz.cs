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
    public partial class CreateQuiz : Form
    {
        private string playerName;
        private List<Question> questionList = new List<Question>();
        public CreateQuiz(string playerName)
        {
            this.playerName = playerName;
            InitializeComponent();
            label3.Text = $"Welcome,{this.playerName}";
            cbQuizType.SelectedIndex = 0; // Set default selection to "Multiple Choice"
            cbCorrectAnswer.SelectedIndex = 0;
            cbQuizType.SelectedIndexChanged += cbQuizType_SelectedIndexChanged;
            GroupTrueFalse.Visible = false;
            panelShortAnswer.Visible = false;
        }

        private void cbQuizType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string selectedType = cbQuizType.SelectedItem?.ToString();

            panelMultipleChoices.Visible = false;
            panelCorrectAnswer.Visible = false;
            GroupTrueFalse.Visible = false;
            panelShortAnswer.Visible = false;

            if (selectedType == "Multiple Choices")
            {
                panelMultipleChoices.Visible = true;
                panelCorrectAnswer.Visible = true;

                btnAddQuestion.Location = new Point(328, 456);
                btnReturn.Location = new Point(44, 456);
            }
            else if (selectedType == "True or False")
            {
                GroupTrueFalse.Visible = true;
                GroupTrueFalse.Location = panelMultipleChoices.Location;

                btnAddQuestion.Location = new Point(GroupTrueFalse.Location.X + 10, GroupTrueFalse.Bottom + 10);
                btnReturn.Location = new Point(btnAddQuestion.Right + 10, btnAddQuestion.Top);
            }
            else if (selectedType == "Type your answer")
            {
                panelShortAnswer.Visible = true;
                panelShortAnswer.Location = panelMultipleChoices.Location;

                btnAddQuestion.Location = new Point(panelShortAnswer.Location.X + 10, panelShortAnswer.Bottom + 10);
                btnReturn.Location = new Point(btnAddQuestion.Right + 10, btnAddQuestion.Top);
            }
        }


        private void Return_Click(object sender, EventArgs e)
        {
            var startPage = new StartPage();
            startPage.SetPlayerName(playerName); // Set the player name
            startPage.Show();
            this.Close();
        }


        private void btnAddQuestion_Click_1(object sender, EventArgs e)
        {
            string questionText = tbAddQuestion.Text.Trim();
            string? quizType = cbQuizType.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(questionText))
            {
                MessageBox.Show("Please enter a question.");
                return;
            }

            Question? selectedQuestion = tbListQuestion.SelectedItem as Question;
            bool isEditing = selectedQuestion != null;

            if (!isEditing && questionList.Any(q => q.Text.Equals(questionText, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("A question with the same text already exists.");
                return;
            }


            Question newQuestion = new Question
            {
                Text = questionText
            };

            if (quizType == "Multiple Choices")
            {
                string optionA = textBox2.Text.Trim();
                string optionB = textBox3.Text.Trim();
                string optionC = textBox4.Text.Trim();
                string optionD = textBox5.Text.Trim();
                string correctKey = cbCorrectAnswer.SelectedItem?.ToString();

                if (string.IsNullOrEmpty(optionA) || string.IsNullOrEmpty(optionB) ||
                    string.IsNullOrEmpty(optionC) || string.IsNullOrEmpty(optionD) ||
                    string.IsNullOrEmpty(correctKey))
                {
                    MessageBox.Show("Please fill in all options and select the correct answer.");
                    return;
                }

                string correctAnswer = correctKey switch
                {
                    "A" => optionA,
                    "B" => optionB,
                    "C" => optionC,
                    "D" => optionD,
                    _ => ""
                };

                newQuestion.Type = Question.QuestionType.MultipleChoice;
                newQuestion.Options = new List<string> { optionA, optionB, optionC, optionD };
                newQuestion.CorrectAnswer = correctAnswer;
            }
            else if (quizType == "True or False")
            {
                if (!radioButton1.Checked && !radioButton2.Checked)
                {
                    MessageBox.Show("Please select True or False.");
                    return;
                }

                newQuestion.Type = Question.QuestionType.TrueFalse;
                newQuestion.Options = new List<string> { "True", "False" };
                newQuestion.CorrectAnswer = radioButton1.Checked ? "True" : "False";
            }
            else if (quizType == "Type your answer")
            {
                string shortAnswer = tbShortAnswer.Text.Trim();
                if (string.IsNullOrEmpty(shortAnswer))
                {
                    MessageBox.Show("Please enter at least one acceptable short answer.");
                    return;
                }

                // Split answers by comma and trim whitespace
                var answers = shortAnswer.Split(',')
                                         .Select(a => a.Trim())
                                         .Where(a => !string.IsNullOrEmpty(a))
                                         .ToList();

                if (answers.Count == 0)
                {
                    MessageBox.Show("Please enter valid short answers.");
                    return;
                }

                newQuestion.Type = Question.QuestionType.ShortAnswer;
                newQuestion.Options = null;
                newQuestion.CorrectAnswer = answers[0]; // Primary answer
                newQuestion.AcceptableAnswers = answers;

            }

            // Update or add
            if (isEditing)
            {
                // Instead of modifying the original, replace it with a new one
                int index = tbListQuestion.SelectedIndex;

                questionList[index] = newQuestion;
                tbListQuestion.Items[index] = newQuestion;

                MessageBox.Show("Question updated.");
                tbListQuestion.ClearSelected();
                btnAddQuestion.Text = "Add";
            }

            else
            {
                questionList.Add(newQuestion);
                tbListQuestion.Items.Add(newQuestion);
                MessageBox.Show("Question added.");
            }

            ClearFormFields();
        }

        private void tbListQuestion_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (tbListQuestion.SelectedItem is Question selectedQuestion)
            {
                // Fill common question data
                tbAddQuestion.Text = selectedQuestion.Text;

                // Reset all fields
                textBox2.Clear(); textBox3.Clear(); textBox4.Clear(); textBox5.Clear();
                cbCorrectAnswer.SelectedIndex = 0;
                radioButton1.Checked = false; radioButton2.Checked = false;
                tbShortAnswer.Clear();

                // Switch UI panel and fill data based on type
                if (selectedQuestion.Type == Question.QuestionType.MultipleChoice)
                {
                    cbQuizType.SelectedItem = "Multiple Choices";

                    if (selectedQuestion.Options?.Count >= 4)
                    {
                        textBox2.Text = selectedQuestion.Options[0];
                        textBox3.Text = selectedQuestion.Options[1];
                        textBox4.Text = selectedQuestion.Options[2];
                        textBox5.Text = selectedQuestion.Options[3];

                        int correctIndex = selectedQuestion.Options.IndexOf(selectedQuestion.CorrectAnswer);
                        if (correctIndex >= 0 && correctIndex < cbCorrectAnswer.Items.Count)
                        {
                            cbCorrectAnswer.SelectedIndex = correctIndex;
                        }
                    }
                }
                else if (selectedQuestion.Type == Question.QuestionType.TrueFalse)
                {
                    cbQuizType.SelectedItem = "True or False";

                    if (selectedQuestion.CorrectAnswer == "True")
                        radioButton1.Checked = true;
                    else if (selectedQuestion.CorrectAnswer == "False")
                        radioButton2.Checked = true;
                }
                else if (selectedQuestion.Type == Question.QuestionType.ShortAnswer)
                {
                    cbQuizType.SelectedItem = "Type your answer";
                    if (selectedQuestion.AcceptableAnswers != null && selectedQuestion.AcceptableAnswers.Count > 0)
                        tbShortAnswer.Text = string.Join(", ", selectedQuestion.AcceptableAnswers);
                    else
                        tbShortAnswer.Text = selectedQuestion.CorrectAnswer;
                }

                btnAddQuestion.Text = "Edit";
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (tbListQuestion.SelectedItem is Question selectedQuestion)
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this question?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    int index = tbListQuestion.SelectedIndex;

                    // Remove from list and ListBox
                    questionList.Remove(selectedQuestion);
                    tbListQuestion.Items.RemoveAt(index);

                    // Clear form and reset
                    ClearFormFields();

                    MessageBox.Show("Question deleted successfully.");
                }
            }
            else
            {
                MessageBox.Show("Please select a question to delete.");
            }
        }

      

        private void btnPlayQuestions_Click(object sender, EventArgs e)
        {
            if (questionList.Count == 0)
            {
                MessageBox.Show("Please add at least one question to play the quiz.");
                return;
            }

            var quizForm = new PlayQuiz(playerName, questionList);
            quizForm.Show();
            this.Hide();
        }

        private void ClearFormFields()
        {
            tbAddQuestion.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            cbCorrectAnswer.SelectedIndex = 0;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            tbShortAnswer.Clear();
            btnAddQuestion.Text = "Add";
            tbListQuestion.ClearSelected();
        }
    }
}
