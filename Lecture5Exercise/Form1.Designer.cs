namespace Lecture5Exercise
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dateTimePicker1 = new DateTimePicker();
            tbDuration = new TextBox();
            cbSeason = new ComboBox();
            button1 = new Button();
            message = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button2 = new Button();
            richTextBox1 = new RichTextBox();
            button3 = new Button();
            label9 = new Label();
            label10 = new Label();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            button4 = new Button();
            richTextBox2 = new RichTextBox();
            label14 = new Label();
            button5 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(65, 28);
            label1.Name = "label1";
            label1.Size = new Size(158, 20);
            label1.TabIndex = 0;
            label1.Text = "Create a new semester";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(65, 75);
            label2.Name = "label2";
            label2.Size = new Size(41, 20);
            label2.TabIndex = 1;
            label2.Text = "Date";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(65, 125);
            label3.Name = "label3";
            label3.Size = new Size(111, 20);
            label3.TabIndex = 2;
            label3.Text = "Duration(week)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(68, 176);
            label4.Name = "label4";
            label4.Size = new Size(56, 20);
            label4.TabIndex = 3;
            label4.Text = "Season";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(163, 74);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 4;
            dateTimePicker1.Value = new DateTime(2005, 4, 12, 0, 0, 0, 0);
            // 
            // tbDuration
            // 
            tbDuration.Location = new Point(207, 122);
            tbDuration.Name = "tbDuration";
            tbDuration.Size = new Size(125, 27);
            tbDuration.TabIndex = 5;
            // 
            // cbSeason
            // 
            cbSeason.FormattingEnabled = true;
            cbSeason.Items.AddRange(new object[] { "Spring", "Summer", "Fall", "Winter" });
            cbSeason.Location = new Point(159, 180);
            cbSeason.Name = "cbSeason";
            cbSeason.Size = new Size(151, 28);
            cbSeason.TabIndex = 6;
            // 
            // button1
            // 
            button1.Location = new Point(327, 232);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 7;
            button1.Text = "Create";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // message
            // 
            message.AutoSize = true;
            message.Location = new Point(78, 261);
            message.Name = "message";
            message.Size = new Size(50, 20);
            message.TabIndex = 8;
            message.Text = "label5";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(78, 349);
            label5.Name = "label5";
            label5.Size = new Size(189, 20);
            label5.TabIndex = 9;
            label5.Text = "Create a name for a person";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(84, 394);
            label6.Name = "label6";
            label6.Size = new Size(80, 20);
            label6.TabIndex = 10;
            label6.Text = "First Name";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(562, 318);
            label7.Name = "label7";
            label7.Size = new Size(0, 20);
            label7.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(84, 458);
            label8.Name = "label8";
            label8.Size = new Size(79, 20);
            label8.TabIndex = 12;
            label8.Text = "Last Name";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(193, 391);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(198, 27);
            textBox1.TabIndex = 13;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(193, 455);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(198, 27);
            textBox2.TabIndex = 14;
            // 
            // button2
            // 
            button2.Location = new Point(96, 509);
            button2.Name = "button2";
            button2.Size = new Size(177, 29);
            button2.TabIndex = 15;
            button2.Text = "Create Name";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(452, 346);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(255, 177);
            richTextBox1.TabIndex = 16;
            richTextBox1.Text = "";
            // 
            // button3
            // 
            button3.Location = new Point(452, 542);
            button3.Name = "button3";
            button3.Size = new Size(255, 29);
            button3.TabIndex = 17;
            button3.Text = "Display all person";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(96, 581);
            label9.Name = "label9";
            label9.Size = new Size(50, 20);
            label9.TabIndex = 18;
            label9.Text = "label9";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(597, 28);
            label10.Name = "label10";
            label10.Size = new Size(156, 20);
            label10.TabIndex = 19;
            label10.Text = "Create a list of people";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(709, 136);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(198, 27);
            textBox3.TabIndex = 23;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(709, 72);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(198, 27);
            textBox4.TabIndex = 22;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(600, 139);
            label11.Name = "label11";
            label11.Size = new Size(79, 20);
            label11.TabIndex = 21;
            label11.Text = "Last Name";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(600, 75);
            label12.Name = "label12";
            label12.Size = new Size(80, 20);
            label12.TabIndex = 20;
            label12.Text = "First Name";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(600, 198);
            label13.Name = "label13";
            label13.Size = new Size(58, 20);
            label13.TabIndex = 24;
            label13.Text = "label13";
            // 
            // button4
            // 
            button4.Location = new Point(957, 237);
            button4.Name = "button4";
            button4.Size = new Size(255, 29);
            button4.TabIndex = 27;
            button4.Text = "Display all person";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // richTextBox2
            // 
            richTextBox2.Location = new Point(957, 41);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(255, 177);
            richTextBox2.TabIndex = 26;
            richTextBox2.Text = "";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(1067, 13);
            label14.Name = "label14";
            label14.Size = new Size(0, 20);
            label14.TabIndex = 25;
            // 
            // button5
            // 
            button5.Location = new Point(600, 252);
            button5.Name = "button5";
            button5.Size = new Size(177, 29);
            button5.TabIndex = 28;
            button5.Text = "Create Name";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1224, 662);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(richTextBox2);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(textBox3);
            Controls.Add(textBox4);
            Controls.Add(label11);
            Controls.Add(label12);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(button3);
            Controls.Add(richTextBox1);
            Controls.Add(button2);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(message);
            Controls.Add(button1);
            Controls.Add(cbSeason);
            Controls.Add(tbDuration);
            Controls.Add(dateTimePicker1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DateTimePicker dateTimePicker1;
        private TextBox tbDuration;
        private ComboBox cbSeason;
        private Button button1;
        private Label message;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button2;
        private RichTextBox richTextBox1;
        private Button button3;
        private Label label9;
        private Label label10;
        private TextBox textBox3;
        private TextBox textBox4;
        private Label label11;
        private Label label12;
        private Label label13;
        private Button button4;
        private RichTextBox richTextBox2;
        private Label label14;
        private Button button5;
    }
}
