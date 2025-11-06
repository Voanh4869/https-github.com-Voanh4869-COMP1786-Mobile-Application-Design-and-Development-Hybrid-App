namespace CourseworkQuiz
{
    partial class Form1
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
            richTextBox1 = new RichTextBox();
            lblQuestion = new Label();
            radioA = new RadioButton();
            radioB = new RadioButton();
            radioC = new RadioButton();
            radioD = new RadioButton();
            GroupMC = new GroupBox();
            tbAnswer = new TextBox();
            label2 = new Label();
            GroupTF = new GroupBox();
            radioTrue = new RadioButton();
            radioFalse = new RadioButton();
            button1 = new Button();
            GroupMC.SuspendLayout();
            GroupTF.SuspendLayout();
            SuspendLayout();
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(12, 12);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(794, 174);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "Question";
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuestion.Location = new Point(12, 12);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(0, 25);
            lblQuestion.TabIndex = 1;
            // 
            // radioA
            // 
            radioA.AutoSize = true;
            radioA.Location = new Point(19, 37);
            radioA.Name = "radioA";
            radioA.Size = new Size(117, 24);
            radioA.TabIndex = 2;
            radioA.TabStop = true;
            radioA.Text = "radioButton1";
            radioA.UseVisualStyleBackColor = true;
            radioA.CheckedChanged += radioA_CheckedChanged;
            // 
            // radioB
            // 
            radioB.AutoSize = true;
            radioB.Location = new Point(19, 76);
            radioB.Name = "radioB";
            radioB.Size = new Size(117, 24);
            radioB.TabIndex = 3;
            radioB.TabStop = true;
            radioB.Text = "radioButton2";
            radioB.UseVisualStyleBackColor = true;
            // 
            // radioC
            // 
            radioC.AutoSize = true;
            radioC.Location = new Point(19, 116);
            radioC.Name = "radioC";
            radioC.Size = new Size(117, 24);
            radioC.TabIndex = 4;
            radioC.TabStop = true;
            radioC.Text = "radioButton3";
            radioC.UseVisualStyleBackColor = true;
            // 
            // radioD
            // 
            radioD.AutoSize = true;
            radioD.Location = new Point(19, 159);
            radioD.Name = "radioD";
            radioD.Size = new Size(117, 24);
            radioD.TabIndex = 5;
            radioD.TabStop = true;
            radioD.Text = "radioButton4";
            radioD.UseVisualStyleBackColor = true;
            // 
            // GroupMC
            // 
            GroupMC.Controls.Add(radioA);
            GroupMC.Controls.Add(radioD);
            GroupMC.Controls.Add(radioB);
            GroupMC.Controls.Add(radioC);
            GroupMC.Location = new Point(27, 209);
            GroupMC.Name = "GroupMC";
            GroupMC.Size = new Size(250, 205);
            GroupMC.TabIndex = 6;
            GroupMC.TabStop = false;
            GroupMC.Text = "Multiple Choices";
            // 
            // tbAnswer
            // 
            tbAnswer.Location = new Point(27, 472);
            tbAnswer.Name = "tbAnswer";
            tbAnswer.Size = new Size(441, 27);
            tbAnswer.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 435);
            label2.Name = "label2";
            label2.Size = new Size(123, 20);
            label2.TabIndex = 8;
            label2.Text = "Type your answer";
            // 
            // GroupTF
            // 
            GroupTF.Controls.Add(radioTrue);
            GroupTF.Controls.Add(radioFalse);
            GroupTF.Location = new Point(333, 209);
            GroupTF.Name = "GroupTF";
            GroupTF.Size = new Size(250, 183);
            GroupTF.TabIndex = 7;
            GroupTF.TabStop = false;
            GroupTF.Text = "Multiple Choices";
            // 
            // radioTrue
            // 
            radioTrue.AutoSize = true;
            radioTrue.Location = new Point(18, 46);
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
            radioFalse.Location = new Point(18, 116);
            radioFalse.Name = "radioFalse";
            radioFalse.Size = new Size(62, 24);
            radioFalse.TabIndex = 3;
            radioFalse.TabStop = true;
            radioFalse.Text = "False";
            radioFalse.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.AppWorkspace;
            button1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(584, 526);
            button1.Name = "button1";
            button1.Size = new Size(139, 47);
            button1.TabIndex = 9;
            button1.Text = "Submit";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(818, 600);
            Controls.Add(button1);
            Controls.Add(GroupTF);
            Controls.Add(label2);
            Controls.Add(tbAnswer);
            Controls.Add(GroupMC);
            Controls.Add(lblQuestion);
            Controls.Add(richTextBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            GroupMC.ResumeLayout(false);
            GroupMC.PerformLayout();
            GroupTF.ResumeLayout(false);
            GroupTF.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private RichTextBox richTextBox1;
        private Label lblQuestion;
        private RadioButton radioA;
        private RadioButton radioB;
        private RadioButton radioC;
        private RadioButton radioD;
        private GroupBox GroupMC;
        private TextBox tbAnswer;
        private Label label2;
        private GroupBox GroupTF;
        private RadioButton radioTrue;
        private RadioButton radioFalse;
        private Button button1;
    }
}
