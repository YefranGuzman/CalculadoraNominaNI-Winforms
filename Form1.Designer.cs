namespace CalculadoraNominaNI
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
            textBox1 = new TextBox();
            button1 = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AccessibleName = "lblTitulo";
            label1.AutoSize = true;
            label1.Location = new Point(460, 151);
            label1.Name = "label1";
            label1.Size = new Size(36, 20);
            label1.TabIndex = 0;
            label1.Text = "0.00";
            // 
            // label2
            // 
            label2.AccessibleName = "txtSalarioBruto";
            label2.AutoSize = true;
            label2.Location = new Point(460, 206);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 1;
            label2.Text = "0.00";
            // 
            // textBox1
            // 
            textBox1.AccessibleName = "txtSalarioBruto";
            textBox1.Location = new Point(350, 64);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(153, 27);
            textBox1.TabIndex = 2;
            // 
            // button1
            // 
            button1.AccessibleName = "btnCalcular";
            button1.Location = new Point(529, 64);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 3;
            button1.Text = "Calcular";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AccessibleName = "lblInss";
            label3.AutoSize = true;
            label3.Location = new Point(460, 261);
            label3.Name = "label3";
            label3.Size = new Size(36, 20);
            label3.TabIndex = 5;
            label3.Text = "0.00";
            // 
            // label4
            // 
            label4.AccessibleName = "lblIr";
            label4.AutoSize = true;
            label4.Location = new Point(370, 9);
            label4.Name = "label4";
            label4.Size = new Size(126, 20);
            label4.TabIndex = 6;
            label4.Text = "Calculadora de IR";
            // 
            // label5
            // 
            label5.AccessibleName = "lblNeto";
            label5.AutoSize = true;
            label5.Location = new Point(315, 151);
            label5.Name = "label5";
            label5.Size = new Size(107, 20);
            label5.TabIndex = 7;
            label5.Text = "INSS LABORAL";
            // 
            // label6
            // 
            label6.AccessibleName = "lblNeto";
            label6.AutoSize = true;
            label6.Location = new Point(315, 206);
            label6.Name = "label6";
            label6.Size = new Size(22, 20);
            label6.TabIndex = 8;
            label6.Text = "IR";
            // 
            // label7
            // 
            label7.AccessibleName = "lblNeto";
            label7.AutoSize = true;
            label7.Location = new Point(315, 261);
            label7.Name = "label7";
            label7.Size = new Size(92, 20);
            label7.TabIndex = 9;
            label7.Text = "Salario Neto";
            // 
            // label8
            // 
            label8.AccessibleName = "";
            label8.AutoSize = true;
            label8.Location = new Point(214, 67);
            label8.Name = "label8";
            label8.Size = new Size(128, 20);
            label8.TabIndex = 10;
            label8.Text = "Ingrese su Salario:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private Button button1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
    }
}
