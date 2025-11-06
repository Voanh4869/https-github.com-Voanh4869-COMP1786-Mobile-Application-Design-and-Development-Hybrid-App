namespace WinFormsApp3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        
        bool AreYouReady = false; //When the app stars, the user is not ready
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
            button1 = new Button();
            lblReady = new Label();
            label1 = new Label();
            tbTemperature = new TextBox();
            btnAdvice = new Button();
            lblAdvice = new Label();
            label2 = new Label();
            tbBirthYear = new TextBox();
            btnCalculateAge = new Button();
            lblAge = new Label();
            label3 = new Label();
            label4 = new Label();
            tbConverter = new TextBox();
            checkBox1 = new CheckBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(265, 53);
            button1.Name = "button1";
            button1.Size = new Size(126, 29);
            button1.TabIndex = 0;
            button1.Text = "Ready";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblReady
            // 
            lblReady.AutoSize = true;
            lblReady.Font = new Font("Segoe UI", 11F);
            lblReady.Location = new Point(113, 106);
            lblReady.Name = "lblReady";
            lblReady.Size = new Size(465, 25);
            lblReady.TabIndex = 1;
            lblReady.Text = "You are not ready. Please press the button to be ready";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(14, 168);
            label1.Name = "label1";
            label1.Size = new Size(159, 23);
            label1.TabIndex = 2;
            label1.Text = "Temperature now is";
            // 
            // tbTemperature
            // 
            tbTemperature.Location = new Point(179, 168);
            tbTemperature.Name = "tbTemperature";
            tbTemperature.Size = new Size(270, 27);
            tbTemperature.TabIndex = 3;
            tbTemperature.TextChanged += tbTemperature_TextChanged;
            // 
            // btnAdvice
            // 
            btnAdvice.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdvice.ForeColor = SystemColors.Desktop;
            btnAdvice.Location = new Point(265, 213);
            btnAdvice.Name = "btnAdvice";
            btnAdvice.Size = new Size(126, 34);
            btnAdvice.TabIndex = 4;
            btnAdvice.Text = "Get Advice";
            btnAdvice.UseVisualStyleBackColor = true;
            btnAdvice.Click += button2_Click;
            // 
            // lblAdvice
            // 
            lblAdvice.AutoSize = true;
            lblAdvice.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdvice.Location = new Point(14, 257);
            lblAdvice.Name = "lblAdvice";
            lblAdvice.Size = new Size(111, 23);
            lblAdvice.TabIndex = 5;
            lblAdvice.Text = "My Advice is";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Symbol", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Highlight;
            label2.Location = new Point(14, 349);
            label2.Name = "label2";
            label2.Size = new Size(139, 23);
            label2.TabIndex = 6;
            label2.Text = "Your Birth Year";
            // 
            // tbBirthYear
            // 
            tbBirthYear.Location = new Point(189, 345);
            tbBirthYear.Name = "tbBirthYear";
            tbBirthYear.Size = new Size(202, 27);
            tbBirthYear.TabIndex = 7;
            // 
            // btnCalculateAge
            // 
            btnCalculateAge.BackColor = SystemColors.ControlDark;
            btnCalculateAge.Location = new Point(452, 343);
            btnCalculateAge.Name = "btnCalculateAge";
            btnCalculateAge.Size = new Size(126, 29);
            btnCalculateAge.TabIndex = 8;
            btnCalculateAge.Text = "Calculate age";
            btnCalculateAge.UseVisualStyleBackColor = false;
            btnCalculateAge.Click += btnCalculateAge_Click;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(14, 396);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(88, 20);
            lblAge.TabIndex = 9;
            lblAge.Text = "Your age is :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.Desktop;
            label3.Location = new Point(847, 57);
            label3.Name = "label3";
            label3.Size = new Size(210, 25);
            label3.TabIndex = 10;
            label3.Text = "Temperature Converter";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(748, 110);
            label4.Name = "label4";
            label4.Size = new Size(165, 20);
            label4.TabIndex = 11;
            label4.Text = "Input your temperature:";
            // 
            // tbConverter
            // 
            tbConverter.Location = new Point(932, 110);
            tbConverter.Name = "tbConverter";
            tbConverter.Size = new Size(185, 27);
            tbConverter.TabIndex = 12;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(919, 187);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(101, 24);
            checkBox1.TabIndex = 13;
            checkBox1.Text = "checkBox1";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1263, 487);
            Controls.Add(checkBox1);
            Controls.Add(tbConverter);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(lblAge);
            Controls.Add(btnCalculateAge);
            Controls.Add(tbBirthYear);
            Controls.Add(label2);
            Controls.Add(lblAdvice);
            Controls.Add(btnAdvice);
            Controls.Add(tbTemperature);
            Controls.Add(label1);
            Controls.Add(lblReady);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label lblReady;
        private Label label1;
        private TextBox tbTemperature;
        private Button btnAdvice;
        private Label lblAdvice;
        private Label label2;
        private TextBox tbBirthYear;
        private Button btnCalculateAge;
        private Label lblAge;
        private Label label3;
        private Label label4;
        private TextBox tbConverter;
        private CheckBox checkBox1;
    }
}
