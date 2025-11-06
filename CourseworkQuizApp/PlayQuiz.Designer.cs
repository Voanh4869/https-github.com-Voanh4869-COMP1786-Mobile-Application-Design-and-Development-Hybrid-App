namespace CourseworkQuizApp
{
    partial class PlayQuiz
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tbQuestion = new RichTextBox();
            GroupMC = new GroupBox();
            radioD = new RadioButton();
            radioA = new RadioButton();
            radioC = new RadioButton();
            radioB = new RadioButton();
            GroupTF = new GroupBox();
            radioTrue = new RadioButton();
            radioFalse = new RadioButton();
            btnSubmit = new Button();
            tbAnswer = new TextBox();
            lblAnswer = new Label();
            GroupMC.SuspendLayout();
            GroupTF.SuspendLayout();
            SuspendLayout();
            // 
            // tbQuestion
            // 
            tbQuestion.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tbQuestion.Location = new Point(5, 9);
            tbQuestion.Name = "tbQuestion";
            tbQuestion.Size = new Size(741, 120);
            tbQuestion.TabIndex = 0;
            tbQuestion.Text = "Question";
            // 
            // GroupMC
            // 
            GroupMC.Controls.Add(radioD);
            GroupMC.Controls.Add(radioA);
            GroupMC.Controls.Add(radioC);
            GroupMC.Controls.Add(radioB);
            GroupMC.Location = new Point(15, 152);
            GroupMC.Name = "GroupMC";
            GroupMC.Size = new Size(250, 178);
            GroupMC.TabIndex = 1;
            GroupMC.TabStop = false;
            GroupMC.Text = "Multiple Choices";
            // 
            // radioD
            // 
            radioD.AutoSize = true;
            radioD.Location = new Point(6, 128);
            radioD.Name = "radioD";
            radioD.Size = new Size(117, 24);
            radioD.TabIndex = 5;
            radioD.TabStop = true;
            radioD.Text = "radioButton4";
            radioD.UseVisualStyleBackColor = true;
            // 
            // radioA
            // 
            radioA.AutoSize = true;
            radioA.Location = new Point(6, 28);
            radioA.Name = "radioA";
            radioA.Size = new Size(117, 24);
            radioA.TabIndex = 2;
            radioA.TabStop = true;
            radioA.Text = "radioButton1";
            radioA.UseVisualStyleBackColor = true;
            // 
            // radioC
            // 
            radioC.AutoSize = true;
            radioC.Location = new Point(6, 95);
            radioC.Name = "radioC";
            radioC.Size = new Size(117, 24);
            radioC.TabIndex = 4;
            radioC.TabStop = true;
            radioC.Text = "radioButton3";
            radioC.UseVisualStyleBackColor = true;
            // 
            // radioB
            // 
            radioB.AutoSize = true;
            radioB.Location = new Point(6, 62);
            radioB.Name = "radioB";
            radioB.Size = new Size(117, 24);
            radioB.TabIndex = 3;
            radioB.TabStop = true;
            radioB.Text = "radioButton2";
            radioB.UseVisualStyleBackColor = true;
            // 
            // GroupTF
            // 
            GroupTF.Controls.Add(radioTrue);
            GroupTF.Controls.Add(radioFalse);
            GroupTF.Location = new Point(424, 152);
            GroupTF.Name = "GroupTF";
            GroupTF.Size = new Size(226, 135);
            GroupTF.TabIndex = 6;
            GroupTF.TabStop = false;
            GroupTF.Text = "Multiple Choices";
            // 
            // radioTrue
            // 
            radioTrue.AutoSize = true;
            radioTrue.Location = new Point(6, 38);
            radioTrue.Name = "radioTrue";
            radioTrue.Size = new Size(58, 24);
            radioTrue.TabIndex = 2;
            radioTrue.TabStop = true;
            radioTrue.Text = "True";
            radioTrue.UseVisualStyleBackColor = true;
            // 
            // radioFalse
            // 
            radioFalse.AutoSize = true;
            radioFalse.Location = new Point(6, 83);
            radioFalse.Name = "radioFalse";
            radioFalse.Size = new Size(62, 24);
            radioFalse.TabIndex = 4;
            radioFalse.TabStop = true;
            radioFalse.Text = "False";
            radioFalse.UseVisualStyleBackColor = true;
            radioFalse.CheckedChanged += radioFalse_CheckedChanged;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(542, 338);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(108, 29);
            btnSubmit.TabIndex = 9;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // tbAnswer
            // 
            tbAnswer.Location = new Point(15, 382);
            tbAnswer.Name = "tbAnswer";
            tbAnswer.Size = new Size(501, 27);
            tbAnswer.TabIndex = 10;
            // 
            // lblAnswer
            // 
            lblAnswer.AutoSize = true;
            lblAnswer.Location = new Point(15, 338);
            lblAnswer.Name = "lblAnswer";
            lblAnswer.Size = new Size(156, 20);
            lblAnswer.TabIndex = 11;
            lblAnswer.Text = "Type your answer here";
            // 
            // PlayQuiz
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(756, 394);
            Controls.Add(lblAnswer);
            Controls.Add(tbAnswer);
            Controls.Add(btnSubmit);
            Controls.Add(GroupTF);
            Controls.Add(GroupMC);
            Controls.Add(tbQuestion);
            Name = "PlayQuiz";
            Text = "PlayQuiz";
            GroupMC.ResumeLayout(false);
            GroupMC.PerformLayout();
            GroupTF.ResumeLayout(false);
            GroupTF.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox tbQuestion;
        private GroupBox GroupMC;
        private RadioButton radioA;
        private RadioButton radioB;
        private RadioButton radioC;
        private RadioButton radioD;
        private GroupBox GroupTF;
        private RadioButton radioTrue;
        private RadioButton radioFalse;
        private Button btnSubmit;
        private TextBox tbAnswer;
        private Label lblAnswer;
    }
}
