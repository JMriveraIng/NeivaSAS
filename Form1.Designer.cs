namespace NeivaSAS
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
            Clave = new TextBox();
            button1 = new Button();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(32, 87);
            label1.Name = "label1";
            label1.Size = new Size(94, 37);
            label1.TabIndex = 0;
            label1.Text = "CLAVE";
            label1.Click += label1_Click;
            // 
            // Clave
            // 
            Clave.Location = new Point(132, 101);
            Clave.Name = "Clave";
            Clave.Size = new Size(199, 23);
            Clave.TabIndex = 1;
            Clave.UseSystemPasswordChar = true;
            // 
            // button1
            // 
            button1.Location = new Point(205, 143);
            button1.Name = "button1";
            button1.Size = new Size(126, 37);
            button1.TabIndex = 2;
            button1.Text = "Ingresar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20F);
            label2.Location = new Point(95, 31);
            label2.Name = "label2";
            label2.Size = new Size(154, 37);
            label2.TabIndex = 3;
            label2.Text = "NEIVA S.A.S";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 231);
            label3.Name = "label3";
            label3.Size = new Size(171, 15);
            label3.TabIndex = 4;
            label3.Text = "Jhonny Mauricio Rivera Ruseria";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(353, 255);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(Clave);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Label label2;
        private Label label3;
        public TextBox Clave;
    }
}
