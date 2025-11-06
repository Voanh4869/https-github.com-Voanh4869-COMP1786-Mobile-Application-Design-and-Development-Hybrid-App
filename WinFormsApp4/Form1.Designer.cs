namespace WinFormsApp4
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
            tbDay = new TextBox();
            button1 = new Button();
            lblDay = new Label();
            label2 = new Label();
            tbNumber = new TextBox();
            btnDo = new Button();
            btnWhile = new Button();
            btnFor = new Button();
            listDo = new ListBox();
            listWhile = new ListBox();
            listFor = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 12);
            label1.Name = "label1";
            label1.Size = new Size(141, 20);
            label1.TabIndex = 0;
            label1.Text = "Number from 1 to 7";
            // 
            // tbDay
            // 
            tbDay.Location = new Point(200, 12);
            tbDay.Name = "tbDay";
            tbDay.Size = new Size(198, 27);
            tbDay.TabIndex = 1;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.Desktop;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(304, 45);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 2;
            button1.Text = "Display";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lblDay
            // 
            lblDay.AutoSize = true;
            lblDay.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDay.Location = new Point(21, 47);
            lblDay.Name = "lblDay";
            lblDay.Size = new Size(95, 23);
            lblDay.TabIndex = 3;
            lblDay.Text = "The day is:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(547, 19);
            label2.Name = "label2";
            label2.Size = new Size(147, 20);
            label2.TabIndex = 4;
            label2.Text = "Multiplicity table for:";
            // 
            // tbNumber
            // 
            tbNumber.Location = new Point(721, 16);
            tbNumber.Name = "tbNumber";
            tbNumber.Size = new Size(186, 27);
            tbNumber.TabIndex = 5;
            // 
            // btnDo
            // 
            btnDo.Location = new Point(552, 59);
            btnDo.Name = "btnDo";
            btnDo.Size = new Size(94, 29);
            btnDo.TabIndex = 6;
            btnDo.Text = "Do";
            btnDo.UseVisualStyleBackColor = true;
            btnDo.Click += btnDo_Click;
            // 
            // btnWhile
            // 
            btnWhile.Location = new Point(770, 59);
            btnWhile.Name = "btnWhile";
            btnWhile.Size = new Size(94, 29);
            btnWhile.TabIndex = 7;
            btnWhile.Text = "While";
            btnWhile.UseVisualStyleBackColor = true;
            btnWhile.Click += btnWhile_Click;
            // 
            // btnFor
            // 
            btnFor.Location = new Point(957, 59);
            btnFor.Name = "btnFor";
            btnFor.Size = new Size(94, 29);
            btnFor.TabIndex = 8;
            btnFor.Text = "For";
            btnFor.UseVisualStyleBackColor = true;
            btnFor.Click += btnFor_Click;
            // 
            // listDo
            // 
            listDo.FormattingEnabled = true;
            listDo.Location = new Point(554, 101);
            listDo.Name = "listDo";
            listDo.Size = new Size(119, 344);
            listDo.TabIndex = 9;
            listDo.SelectedIndexChanged += listDo_SelectedIndexChanged;
            // 
            // listWhile
            // 
            listWhile.FormattingEnabled = true;
            listWhile.Location = new Point(770, 101);
            listWhile.Name = "listWhile";
            listWhile.Size = new Size(119, 344);
            listWhile.TabIndex = 10;
            // 
            // listFor
            // 
            listFor.FormattingEnabled = true;
            listFor.Location = new Point(957, 101);
            listFor.Name = "listFor";
            listFor.Size = new Size(119, 344);
            listFor.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1192, 496);
            Controls.Add(listFor);
            Controls.Add(listWhile);
            Controls.Add(listDo);
            Controls.Add(btnFor);
            Controls.Add(btnWhile);
            Controls.Add(btnDo);
            Controls.Add(tbNumber);
            Controls.Add(label2);
            Controls.Add(lblDay);
            Controls.Add(button1);
            Controls.Add(tbDay);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tbDay;
        private Button button1;
        private Label lblDay;
        private Label label2;
        private TextBox tbNumber;
        private Button btnDo;
        private Button btnWhile;
        private Button btnFor;
        private ListBox listDo;
        private ListBox listWhile;
        private ListBox listFor;
    }
}
