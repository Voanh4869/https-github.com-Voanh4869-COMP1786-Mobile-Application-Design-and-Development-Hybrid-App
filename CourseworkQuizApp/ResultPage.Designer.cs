namespace CourseworkQuizApp
{
    partial class ResultPage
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
            lblScore = new Label();
            lblTime = new Label();
            label1 = new Label();
            btnExit = new Button();
            btnRestart = new Button();
            btnShowAnswer = new Button();
            dgvAnswers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvAnswers).BeginInit();
            SuspendLayout();
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblScore.ForeColor = SystemColors.ActiveCaptionText;
            lblScore.Location = new Point(280, 54);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(212, 38);
            lblScore.TabIndex = 0;
            lblScore.Text = "Finishing score";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTime.Location = new Point(346, 115);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(70, 28);
            lblTime.TabIndex = 1;
            lblTime.Text = "label2";
            lblTime.Click += lblTime_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(258, 173);
            label1.Name = "label1";
            label1.Size = new Size(271, 25);
            label1.TabIndex = 2;
            label1.Text = "Do you want to exit this page?";
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.DodgerBlue;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(133, 260);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(115, 39);
            btnExit.TabIndex = 3;
            btnExit.Text = "Confirm";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnRestart
            // 
            btnRestart.BackColor = Color.DodgerBlue;
            btnRestart.FlatStyle = FlatStyle.Flat;
            btnRestart.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRestart.ForeColor = Color.Black;
            btnRestart.Location = new Point(517, 260);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(120, 39);
            btnRestart.TabIndex = 4;
            btnRestart.Text = "Restart";
            btnRestart.UseVisualStyleBackColor = false;
            btnRestart.Click += btnRestart_Click;
            // 
            // btnShowAnswer
            // 
            btnShowAnswer.BackColor = Color.DodgerBlue;
            btnShowAnswer.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowAnswer.ForeColor = Color.Black;
            btnShowAnswer.Location = new Point(267, 332);
            btnShowAnswer.Name = "btnShowAnswer";
            btnShowAnswer.Size = new Size(225, 40);
            btnShowAnswer.TabIndex = 5;
            btnShowAnswer.Text = "Show answers";
            btnShowAnswer.UseVisualStyleBackColor = false;
            btnShowAnswer.Click += btnShowAnswer_Click;
            // 
            // dgvAnswers
            // 
            dgvAnswers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAnswers.Location = new Point(42, 24);
            dgvAnswers.Name = "dgvAnswers";
            dgvAnswers.RowHeadersWidth = 51;
            dgvAnswers.Size = new Size(701, 211);
            dgvAnswers.TabIndex = 6;
            dgvAnswers.CellContentClick += dataGridView1_CellContentClick;
            // 
            // ResultPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvAnswers);
            Controls.Add(btnShowAnswer);
            Controls.Add(btnRestart);
            Controls.Add(btnExit);
            Controls.Add(label1);
            Controls.Add(lblTime);
            Controls.Add(lblScore);
            ForeColor = Color.Black;
            Name = "ResultPage";
            Text = "ResultPage";
            ((System.ComponentModel.ISupportInitialize)dgvAnswers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblScore;
        private Label lblTime;
        private Label label1;
        private Button btnExit;
        private Button btnRestart;
        private Button btnShowAnswer;
        private DataGridView dgvAnswers;
    }
}