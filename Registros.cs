using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NeivaSAS
{
    public partial class Registros : Form
    {
        Stack<PilaAcueducto> acueducto = new Stack<PilaAcueducto>();

        private Double factura = 0;
        private Double matricula = 0;
        private string fechas = "";
        private string nombre = "";
        private string direccion = "";
        private string estrato = "";
        private string residencial = "";
        private int Metroscubicos = 0;
        private int consumo = 0;
        private string fechaPago = "";

        public Registros()
        {
            InitializeComponent();
        }

        //BOTON REGISTRAR DATOS 
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                factura = Convert.ToDouble(Factura.Text);
                matricula = Convert.ToDouble(Matricula.Text);
                fechas = Fechas1.Text;
                nombre = Nombres.Text;
                direccion = Direcciones.Text;
                estrato = Estratos.Text;
                residencial = Residenciales.Text;
                Metroscubicos = int.Parse(MetrosConsumidos.Text);
                consumo = int.Parse(Consumo.Text);
                fechaPago = Fechas2.Text;

                PilaAcueducto claseAcueducto = new PilaAcueducto(factura, matricula, fechas, nombre, direccion, estrato, residencial,
                    Metroscubicos, consumo, fechaPago);

                //VALIDACION DE ESPACIOS EN BLANCO PARA NO DEJAR NINGUN DATO FALTANTE
                if (Factura.Text == "0" || string.IsNullOrEmpty(Factura.Text))
                {
                    MessageBox.Show("NO SE REGISTRO NUMERO DE FACTURA");
                    return;
                }
                if (Matricula.Text == "0" || string.IsNullOrEmpty(Matricula.Text))
                {
                    MessageBox.Show("NO SE REGISTRO NUMERO DE MATRICULA");
                    return;
                }
                if (Fechas1.SelectedIndex == -1)
                {
                    MessageBox.Show("NO SE HA ELEGIDO MES DE FACTURACION");
                    return;
                }
                if (Nombres.Text == "Nombre" || Nombres.Text == "")
                {
                    MessageBox.Show("NO SE REGISTRA NOMBRE");
                    return;
                }
                if (Direcciones.Text == "Direccion" || Direcciones.Text == "")
                {
                    MessageBox.Show("NO SE HA DIGITADO UNA DIRECCINO VALIDA");
                    return;
                }
                if (Estratos.SelectedIndex == -1)
                {
                    MessageBox.Show("NO SE HA ELEGIDO ESTRATO");
                    return;
                }
                if (Residenciales.SelectedIndex == -1)
                {
                    MessageBox.Show("NO SE HA ELEGIDO TIPO DE RESIDENCIA");
                    return;
                }

                //SE INSERTAN LOS DATOS REGISTRADOS EN LA CLASE CONSTRUCTOR A LA PILA "Stack<acueducto>"
                acueducto.Push(claseAcueducto);
                MessageBox.Show("Registro Guardado");

                //SE INSERTAN LOS DATOS DE LA PILA "Stack<acueducto>" AL OBJETO DATAGRIDVIEW 
                MatrizDatos.DataSource = null;
                MatrizDatos.DataSource = acueducto.ToArray();

                //SE RECORREN LOS DATOS REGISTRADOS EN LA COLUMNA "totalConsumo" Y SE SUMAN
                double total = 0;
                foreach (DataGridViewRow row in MatrizDatos.Rows)
                {
                    total += Convert.ToDouble(row.Cells["totalConsumo"].Value);
                }
                //SE AÑADE LA SUMATORIA ALA CAJA DE TEXTO EXTERNA
                CostoTotal.Text = total.ToString();

                //SE LIMPIA EL FORMULARIO
                Factura.Text = "0";
                Matricula.Text = "0";
                Fechas1.Text = "0";
                Nombres.Text = "Nombre";
                Direcciones.Text = "Direccion";
                Estratos.Text = "0";
                Residenciales.Text = "Elegir";
                MetrosConsumidos.Text = "0";
            }
            catch
            {
                MessageBox.Show("HAY CAMPOS VACIOS O VALORES NUMERICOS INCORRECTOS");
            }

        }

        //BOTON DE SALIR
        private void sALIRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //BOTON ELEIMINAR ULTIMO REGISTRO
        private void eLIMINARREGISTROToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PilaAcueducto claseAcueducto = new PilaAcueducto(factura, matricula, fechas, nombre, direccion, estrato, residencial,
                  Metroscubicos, consumo, fechaPago);
            if (acueducto.Count != 0)
            {
                claseAcueducto = acueducto.Pop();
                MatrizDatos.DataSource = acueducto.ToArray();
            }

            //SE RECORREN LOS DATOS REGISTRADOS EN LA COLUMNA "totalConsumo" Y SE SUMAN
            double total = 0;
            foreach (DataGridViewRow row in MatrizDatos.Rows)
            {
                total += Convert.ToDouble(row.Cells["totalConsumo"].Value);
            }
            //SE AÑADE LA SUMATORIA ALA CAJA DE TEXTO EXTERNA
            CostoTotal.Text = total.ToString();
        }

        //CALCULO INMEDIATO DE COSTO POR METRO CUBICO AL DIGITAR VALOR
        private void MetrosConsumidos_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Double conversion = Convert.ToDouble(MetrosConsumidos.Text);
                Double costo = conversion * 2000;
                Consumo.Text = costo.ToString();

            }
            catch
            {

            }
        }

        //RESTRICCION DE DATOS NUMERICOS UNICAMENTE CAMPO "METROS CONSUMIDOS"
        private void MetrosConsumidos_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 32 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Dato no valid");
                e.Handled = true;
                return;
            }
        }
        //RESTRICCION DE DATOS NUMERICOS UNICAMENTE CAMPO "Factura"
        private void Factura_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 32 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Dato no valid");
                e.Handled = true;
                return;
            }
        }
        //RESTRICCION DE DATOS NUMERICOS UNICAMENTE CAMPO "Matricula"
        private void Matricula_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 32 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                MessageBox.Show("Dato no valid");
                e.Handled = true;
                return;
            }
        }

        
    }
}
