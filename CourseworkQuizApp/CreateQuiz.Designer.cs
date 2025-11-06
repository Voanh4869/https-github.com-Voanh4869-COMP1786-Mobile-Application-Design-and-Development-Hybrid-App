namespace CourseworkQuizApp
{
    partial class CreateQuiz
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            cbQuizType = new ComboBox();
            btnReturn = new Button();
            label4 = new Label();
            tbAddQuestion = new TextBox();
            label5 = new Label();
            textBox2 = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            label9 = new Label();
            cbCorrectAnswer = new ComboBox();
            btnAddQuestion = new Button();
            GroupTrueFalse = new GroupBox();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            panelMultipleChoices = new Panel();
            tbListQuestion = new ListBox();
            panelCorrectAnswer = new Panel();
            btnDelete = new Button();
            label10 = new Label();
            panelShortAnswer = new Panel();
            tbShortAnswer = new TextBox();
            btnPlayQuestions = new Button();
            GroupTrueFalse.SuspendLayout();
            panelMultipleChoices.SuspendLayout();
            panelCorrectAnswer.SuspendLayout();
            panelShortAnswer.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(471, 31);
            label1.Name = "label1";
            label1.Size = new Size(214, 28);
            label1.TabIndex = 0;
            label1.Text = "Create your own quiz";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(40, 91);
            label2.Name = "label2";
            label2.Size = new Size(206, 23);
            label2.TabIndex = 1;
            label2.Text = "Select your type of quiz:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(44, 39);
            label3.Name = "label3";
            label3.Size = new Size(159, 20);
            label3.TabIndex = 3;
            label3.Text = "Welcome, playerName";
            // 
            // cbQuizType
            // 
            cbQuizType.FormattingEnabled = true;
            cbQuizType.Items.AddRange(new object[] { "Multiple Choices", "True or False", "Type your answer" });
            cbQuizType.Location = new Point(254, 91);
            cbQuizType.Name = "cbQuizType";
            cbQuizType.Size = new Size(190, 28);
            cbQuizType.TabIndex = 4;
            cbQuizType.SelectedIndexChanged += cbQuizType_SelectedIndexChanged;
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(136, 451);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(94, 29);
            btnReturn.TabIndex = 5;
            btnReturn.Text = "Return";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += Return_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(44, 155);
            label4.Name = "label4";
            label4.Size = new Size(86, 23);
            label4.TabIndex = 6;
            label4.Text = "Question:";
            // 
            // tbAddQuestion
            // 
            tbAddQuestion.Location = new Point(136, 154);
            tbAddQuestion.Name = "tbAddQuestion";
            tbAddQuestion.Size = new Size(358, 27);
            tbAddQuestion.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(17, 15);
            label5.Name = "label5";
            label5.Size = new Size(93, 23);
            label5.TabIndex = 8;
            label5.Text = "Option A: ";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(116, 15);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(286, 27);
            textBox2.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(17, 62);
            label6.Name = "label6";
            label6.Size = new Size(92, 23);
            label6.TabIndex = 10;
            label6.Text = "Option B: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(17, 108);
            label7.Name = "label7";
            label7.Size = new Size(92, 23);
            label7.TabIndex = 11;
            label7.Text = "Option C: ";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(17, 149);
            label8.Name = "label8";
            label8.Size = new Size(94, 23);
            label8.TabIndex = 12;
            label8.Text = "Option D: ";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(116, 58);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(286, 27);
            textBox3.TabIndex = 13;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(116, 104);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(286, 27);
            textBox4.TabIndex = 14;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(116, 148);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(286, 27);
            textBox5.TabIndex = 15;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(3, 13);
            label9.Name = "label9";
            label9.Size = new Size(144, 23);
            label9.TabIndex = 17;
            label9.Text = "Correct Answer: ";
            // 
            // cbCorrectAnswer
            // 
            cbCorrectAnswer.FormattingEnabled = true;
            cbCorrectAnswer.Items.AddRange(new object[] { "A", "B", "C", "D" });
            cbCorrectAnswer.Location = new Point(153, 13);
            cbCorrectAnswer.Name = "cbCorrectAnswer";
            cbCorrectAnswer.Size = new Size(93, 28);
            cbCorrectAnswer.TabIndex = 18;
            // 
            // btnAddQuestion
            // 
            btnAddQuestion.Location = new Point(36, 451);
            btnAddQuestion.Name = "btnAddQuestion";
            btnAddQuestion.Size = new Size(94, 29);
            btnAddQuestion.TabIndex = 19;
            btnAddQuestion.Text = "Add";
            btnAddQuestion.UseVisualStyleBackColor = true;
            btnAddQuestion.Click += btnAddQuestion_Click_1;
            // 
            // GroupTrueFalse
            // 
            GroupTrueFalse.Controls.Add(radioButton2);
            GroupTrueFalse.Controls.Add(radioButton1);
            GroupTrueFalse.Location = new Point(471, 481);
            GroupTrueFalse.Name = "GroupTrueFalse";
            GroupTrueFalse.Size = new Size(348, 93);
            GroupTrueFalse.TabIndex = 20;
            GroupTrueFalse.TabStop = false;
            GroupTrueFalse.Text = "Choose your answer";
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(197, 37);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(62, 24);
            radioButton2.TabIndex = 1;
            radioButton2.TabStop = true;
            radioButton2.Text = "False";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(16, 37);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(58, 24);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "True";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // panelMultipleChoices
            // 
            panelMultipleChoices.Controls.Add(label5);
            panelMultipleChoices.Controls.Add(textBox2);
            panelMultipleChoices.Controls.Add(label6);
            panelMultipleChoices.Controls.Add(textBox3);
            panelMultipleChoices.Controls.Add(label7);
            panelMultipleChoices.Controls.Add(textBox4);
            panelMultipleChoices.Controls.Add(textBox5);
            panelMultipleChoices.Controls.Add(label8);
            panelMultipleChoices.Location = new Point(28, 187);
            panelMultipleChoices.Name = "panelMultipleChoices";
            panelMultipleChoices.Size = new Size(414, 194);
            panelMultipleChoices.TabIndex = 21;
            // 
            // tbListQuestion
            // 
            tbListQuestion.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tbListQuestion.FormattingEnabled = true;
            tbListQuestion.Location = new Point(706, 80);
            tbListQuestion.Name = "tbListQuestion";
            tbListQuestion.Size = new Size(335, 354);
            tbListQuestion.TabIndex = 22;
            tbListQuestion.SelectedIndexChanged += tbListQuestion_SelectedIndexChanged_1;
            // 
            // panelCorrectAnswer
            // 
            panelCorrectAnswer.Controls.Add(label9);
            panelCorrectAnswer.Controls.Add(cbCorrectAnswer);
            panelCorrectAnswer.Location = new Point(45, 376);
            panelCorrectAnswer.Name = "panelCorrectAnswer";
            panelCorrectAnswer.Size = new Size(264, 48);
            panelCorrectAnswer.TabIndex = 23;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(825, 451);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 24;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(12, 13);
            label10.Name = "label10";
            label10.Size = new Size(144, 23);
            label10.TabIndex = 19;
            label10.Text = "Correct Answer: ";
            // 
            // panelShortAnswer
            // 
            panelShortAnswer.Controls.Add(tbShortAnswer);
            panelShortAnswer.Controls.Add(label10);
            panelShortAnswer.Location = new Point(28, 564);
            panelShortAnswer.Name = "panelShortAnswer";
            panelShortAnswer.Size = new Size(528, 49);
            panelShortAnswer.TabIndex = 25;
            // 
            // tbShortAnswer
            // 
            tbShortAnswer.Location = new Point(156, 13);
            tbShortAnswer.Name = "tbShortAnswer";
            tbShortAnswer.Size = new Size(330, 27);
            tbShortAnswer.TabIndex = 20;
            // 
            // btnPlayQuestions
            // 
            btnPlayQuestions.Location = new Point(825, 492);
            btnPlayQuestions.Name = "btnPlayQuestions";
            btnPlayQuestions.Size = new Size(94, 29);
            btnPlayQuestions.TabIndex = 26;
            btnPlayQuestions.Text = "Play";
            btnPlayQuestions.UseVisualStyleBackColor = true;
            btnPlayQuestions.Click += btnPlayQuestions_Click;
            // 
            // CreateQuiz
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(1070, 640);
            Controls.Add(btnPlayQuestions);
            Controls.Add(panelShortAnswer);
            Controls.Add(btnDelete);
            Controls.Add(panelCorrectAnswer);
            Controls.Add(tbListQuestion);
            Controls.Add(panelMultipleChoices);
            Controls.Add(GroupTrueFalse);
            Controls.Add(btnAddQuestion);
            Controls.Add(tbAddQuestion);
            Controls.Add(label4);
            Controls.Add(btnReturn);
            Controls.Add(cbQuizType);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "CreateQuiz";
            Text = "CreateQuiz";
            GroupTrueFalse.ResumeLayout(false);
            GroupTrueFalse.PerformLayout();
            panelMultipleChoices.ResumeLayout(false);
            panelMultipleChoices.PerformLayout();
            panelCorrectAnswer.ResumeLayout(false);
            panelCorrectAnswer.PerformLayout();
            panelShortAnswer.ResumeLayout(false);
            panelShortAnswer.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox cbQuizType;
        private Button btnReturn;
        private Label label4;
        private TextBox tbAddQuestion;
        private Label label5;
        private TextBox textBox2;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private Label label9;
        private ComboBox cbCorrectAnswer;
        private Button btnAddQuestion;
        private GroupBox GroupTrueFalse;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private Panel panelMultipleChoices;
        private ListBox tbListQuestion;
        private Panel panelCorrectAnswer;
        private Button btnDelete;
        private Label label10;
        private Panel panelShortAnswer;
        private TextBox tbShortAnswer;
        private Button btnPlayQuestions;
    }
}