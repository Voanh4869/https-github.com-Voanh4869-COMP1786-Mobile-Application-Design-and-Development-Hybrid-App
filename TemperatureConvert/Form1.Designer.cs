namespace TemperatureConvert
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
            tbTemperature = new TextBox();
            rbtnFtoC = new RadioButton();
            rbtnCtoF = new RadioButton();
            groupBox1 = new GroupBox();
            btnCalculate = new Button();
            lblResult = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(105, 50);
            label1.Name = "label1";
            label1.Size = new Size(321, 38);
            label1.TabIndex = 0;
            label1.Text = "Temperature Converter";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(115, 114);
            label2.Name = "label2";
            label2.Size = new Size(197, 25);
            label2.TabIndex = 1;
            label2.Text = "Input your temperature";
            // 
            // tbTemperature
            // 
            tbTemperature.Location = new Point(318, 115);
            tbTemperature.Name = "tbTemperature";
            tbTemperature.Size = new Size(245, 27);
            tbTemperature.TabIndex = 2;
            // 
            // rbtnFtoC
            // 
            rbtnFtoC.AutoSize = true;
            rbtnFtoC.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbtnFtoC.Location = new Point(40, 26);
            rbtnFtoC.Name = "rbtnFtoC";
            rbtnFtoC.Size = new Size(189, 27);
            rbtnFtoC.TabIndex = 3;
            rbtnFtoC.TabStop = true;
            rbtnFtoC.Text = "Fahrenheit to Celsius";
            rbtnFtoC.UseVisualStyleBackColor = true;
            // 
            // rbtnCtoF
            // 
            rbtnCtoF.AutoSize = true;
            rbtnCtoF.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbtnCtoF.Location = new Point(40, 75);
            rbtnCtoF.Name = "rbtnCtoF";
            rbtnCtoF.Size = new Size(189, 27);
            rbtnCtoF.TabIndex = 4;
            rbtnCtoF.TabStop = true;
            rbtnCtoF.Text = "Celsius to Fahrenheit";
            rbtnCtoF.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.LightGreen;
            groupBox1.Controls.Add(rbtnFtoC);
            groupBox1.Controls.Add(rbtnCtoF);
            groupBox1.Location = new Point(413, 171);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(298, 120);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Choose";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.LightGray;
            btnCalculate.Location = new Point(318, 326);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(245, 29);
            btnCalculate.TabIndex = 6;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(115, 390);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(59, 25);
            lblResult.TabIndex = 7;
            lblResult.Text = "Result";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGreen;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnCalculate);
            Controls.Add(groupBox1);
            Controls.Add(tbTemperature);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox tbTemperature;
        private RadioButton rbtnFtoC;
        private RadioButton rbtnCtoF;
        private GroupBox groupBox1;
        private Button btnCalculate;
        private Label lblResult;
    }
}
