namespace NeivaSAS
{
    partial class Registros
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
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            Consumo = new Label();
            label10 = new Label();
            Factura = new TextBox();
            Matricula = new TextBox();
            Nombres = new TextBox();
            Direcciones = new TextBox();
            MetrosConsumidos = new TextBox();
            Fechas2 = new DateTimePicker();
            Estratos = new ComboBox();
            Residenciales = new ComboBox();
            button1 = new Button();
            Fechas1 = new ComboBox();
            label11 = new Label();
            MatrizDatos = new DataGridView();
            label9 = new Label();
            CostoTotal = new Label();
            label12 = new Label();
            menuStrip1 = new MenuStrip();
            eLIMINARREGISTROToolStripMenuItem = new ToolStripMenuItem();
            sALIRToolStripMenuItem = new ToolStripMenuItem();
            label13 = new Label();
            label14 = new Label();
            ((System.ComponentModel.ISupportInitialize)MatrizDatos).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(12, 63);
            label1.Name = "label1";
            label1.Size = new Size(151, 37);
            label1.TabIndex = 0;
            label1.Text = "No. Factura";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20F);
            label2.Location = new Point(587, 66);
            label2.Name = "label2";
            label2.Size = new Size(177, 37);
            label2.TabIndex = 1;
            label2.Text = "No. Matricula";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20F);
            label3.Location = new Point(568, 161);
            label3.Name = "label3";
            label3.Size = new Size(186, 37);
            label3.TabIndex = 2;
            label3.Text = "Mes facturado";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 20F);
            label4.Location = new Point(12, 26);
            label4.Name = "label4";
            label4.Size = new Size(244, 37);
            label4.TabIndex = 3;
            label4.Text = "Nombre del cliente";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 20F);
            label5.Location = new Point(636, 26);
            label5.Name = "label5";
            label5.Size = new Size(128, 37);
            label5.TabIndex = 4;
            label5.Text = "Direccion";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 20F);
            label6.Location = new Point(12, 105);
            label6.Name = "label6";
            label6.Size = new Size(99, 37);
            label6.TabIndex = 5;
            label6.Text = "Estrato";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 20F);
            label7.Location = new Point(492, 105);
            label7.Name = "label7";
            label7.Size = new Size(272, 37);
            label7.TabIndex = 6;
            label7.Text = "Categoria Residencial";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 20F);
            label8.Location = new Point(23, 215);
            label8.Name = "label8";
            label8.Size = new Size(330, 37);
            label8.TabIndex = 7;
            label8.Text = "Metros cubicos cosumidos";
            // 
            // Consumo
            // 
            Consumo.AutoSize = true;
            Consumo.Font = new Font("Segoe UI", 20F);
            Consumo.Location = new Point(473, 215);
            Consumo.Name = "Consumo";
            Consumo.Size = new Size(0, 37);
            Consumo.TabIndex = 8;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 20F);
            label10.Location = new Point(12, 161);
            label10.Name = "label10";
            label10.Size = new Size(198, 37);
            label10.TabIndex = 9;
            label10.Text = "Fecha de pago ";
            // 
            // Factura
            // 
            Factura.Location = new Point(265, 77);
            Factura.Name = "Factura";
            Factura.Size = new Size(222, 23);
            Factura.TabIndex = 10;
            Factura.Text = "0";
            Factura.KeyPress += Factura_KeyPress;
            // 
            // Matricula
            // 
            Matricula.Location = new Point(770, 78);
            Matricula.Name = "Matricula";
            Matricula.Size = new Size(222, 23);
            Matricula.TabIndex = 11;
            Matricula.Text = "0";
            Matricula.KeyPress += Matricula_KeyPress;
            // 
            // Nombres
            // 
            Nombres.Location = new Point(265, 40);
            Nombres.Name = "Nombres";
            Nombres.Size = new Size(336, 23);
            Nombres.TabIndex = 12;
            Nombres.Text = "Nombre";
            // 
            // Direcciones
            // 
            Direcciones.Location = new Point(770, 40);
            Direcciones.Name = "Direcciones";
            Direcciones.Size = new Size(336, 23);
            Direcciones.TabIndex = 13;
            Direcciones.Text = "Direccion";
            // 
            // MetrosConsumidos
            // 
            MetrosConsumidos.Location = new Point(359, 229);
            MetrosConsumidos.Name = "MetrosConsumidos";
            MetrosConsumidos.Size = new Size(85, 23);
            MetrosConsumidos.TabIndex = 14;
            MetrosConsumidos.Text = "0";
            MetrosConsumidos.TextChanged += MetrosConsumidos_TextChanged;
            MetrosConsumidos.KeyPress += MetrosConsumidos_KeyPress;
            // 
            // Fechas2
            // 
            Fechas2.Location = new Point(265, 173);
            Fechas2.Name = "Fechas2";
            Fechas2.Size = new Size(200, 23);
            Fechas2.TabIndex = 16;
            // 
            // Estratos
            // 
            Estratos.FormattingEnabled = true;
            Estratos.Items.AddRange(new object[] { "1", "2", "3", "4", "5", "6" });
            Estratos.Location = new Point(265, 119);
            Estratos.Name = "Estratos";
            Estratos.Size = new Size(121, 23);
            Estratos.TabIndex = 17;
            Estratos.Text = "0";
            // 
            // Residenciales
            // 
            Residenciales.FormattingEnabled = true;
            Residenciales.Items.AddRange(new object[] { "Residencial", "Comercial", "Urbano" });
            Residenciales.Location = new Point(770, 119);
            Residenciales.Name = "Residenciales";
            Residenciales.Size = new Size(121, 23);
            Residenciales.TabIndex = 18;
            Residenciales.Text = "Elegir";
            // 
            // button1
            // 
            button1.Location = new Point(937, 110);
            button1.Name = "button1";
            button1.Size = new Size(126, 47);
            button1.TabIndex = 19;
            button1.Text = "Registrar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Fechas1
            // 
            Fechas1.FormattingEnabled = true;
            Fechas1.Items.AddRange(new object[] { "ENERO", "FEBRERO", "MARZO", "ABRIL", "MAYO", "JUNIO", "JULIO", "AGOSTO", "SEPTIEMBRE", "OCTUBRE", "NOVIEMBRE", "DICIEMBRE" });
            Fechas1.Location = new Point(770, 173);
            Fechas1.Name = "Fechas1";
            Fechas1.Size = new Size(121, 23);
            Fechas1.TabIndex = 23;
            Fechas1.Text = "0";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 20F);
            label11.Location = new Point(450, 215);
            label11.Name = "label11";
            label11.Size = new Size(32, 37);
            label11.TabIndex = 25;
            label11.Text = "$";
            // 
            // MatrizDatos
            // 
            MatrizDatos.BackgroundColor = Color.Cyan;
            MatrizDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            MatrizDatos.Location = new Point(12, 259);
            MatrizDatos.Name = "MatrizDatos";
            MatrizDatos.Size = new Size(1084, 314);
            MatrizDatos.TabIndex = 27;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 20F);
            label9.Location = new Point(682, 219);
            label9.Name = "label9";
            label9.Size = new Size(195, 37);
            label9.TabIndex = 28;
            label9.Text = "TOTAL COSTOS";
            // 
            // CostoTotal
            // 
            CostoTotal.AutoSize = true;
            CostoTotal.BackColor = Color.White;
            CostoTotal.Font = new Font("Segoe UI", 20F);
            CostoTotal.ForeColor = Color.FromArgb(192, 0, 0);
            CostoTotal.Location = new Point(921, 219);
            CostoTotal.Name = "CostoTotal";
            CostoTotal.Size = new Size(32, 37);
            CostoTotal.TabIndex = 29;
            CostoTotal.Text = "$";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 20F);
            label12.Location = new Point(883, 219);
            label12.Name = "label12";
            label12.Size = new Size(32, 37);
            label12.TabIndex = 30;
            label12.Text = "$";
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Yellow;
            menuStrip1.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            menuStrip1.Items.AddRange(new ToolStripItem[] { eLIMINARREGISTROToolStripMenuItem, sALIRToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1121, 24);
            menuStrip1.TabIndex = 31;
            menuStrip1.Text = "menuStrip1";
            // 
            // eLIMINARREGISTROToolStripMenuItem
            // 
            eLIMINARREGISTROToolStripMenuItem.Name = "eLIMINARREGISTROToolStripMenuItem";
            eLIMINARREGISTROToolStripMenuItem.Size = new Size(136, 20);
            eLIMINARREGISTROToolStripMenuItem.Text = "ELIMINAR REGISTRO";
            eLIMINARREGISTROToolStripMenuItem.Click += eLIMINARREGISTROToolStripMenuItem_Click;
            // 
            // sALIRToolStripMenuItem
            // 
            sALIRToolStripMenuItem.Name = "sALIRToolStripMenuItem";
            sALIRToolStripMenuItem.Size = new Size(52, 20);
            sALIRToolStripMenuItem.Text = "SALIR";
            sALIRToolStripMenuItem.Click += sALIRToolStripMenuItem_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(12, 585);
            label13.Name = "label13";
            label13.Size = new Size(203, 15);
            label13.TabIndex = 32;
            label13.Text = "JHONNY MAURICIO RIVERA RUSERIA";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(1031, 585);
            label14.Name = "label14";
            label14.Size = new Size(65, 15);
            label14.TabIndex = 33;
            label14.Text = "NEIVAS.A.S";
            // 
            // Registros
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 255, 128);
            ClientSize = new Size(1121, 607);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(CostoTotal);
            Controls.Add(label9);
            Controls.Add(MatrizDatos);
            Controls.Add(label11);
            Controls.Add(Fechas1);
            Controls.Add(button1);
            Controls.Add(Residenciales);
            Controls.Add(Estratos);
            Controls.Add(Fechas2);
            Controls.Add(MetrosConsumidos);
            Controls.Add(Direcciones);
            Controls.Add(Nombres);
            Controls.Add(Matricula);
            Controls.Add(Factura);
            Controls.Add(label10);
            Controls.Add(Consumo);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Name = "Registros";
            Text = "Registros";
            ((System.ComponentModel.ISupportInitialize)MatrizDatos).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label10;
        public Label Consumo;
        public TextBox Factura;
        public TextBox Matricula;
        public TextBox Nombres;
        public TextBox Direcciones;
        public TextBox MetrosConsumidos;
        public DateTimePicker Fechas2;
        public ComboBox Estratos;
        public ComboBox Residenciales;
        private Button button1;
        public ComboBox Fechas1;
        public Label label11;
        private DataGridView MatrizDatos;
        private Label label9;
        private Label CostoTotal;
        private Label label12;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem eLIMINARREGISTROToolStripMenuItem;
        private ToolStripMenuItem sALIRToolStripMenuItem;
        private Label label13;
        private Label label14;
    }
}