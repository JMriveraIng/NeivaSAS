using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeivaSAS
{
    internal class ClaveInicio
    {
        public void ClaveValidar(string clave) {
            Form1 inicio = new Form1();
            Registros reg = new Registros();
            if (clave == "123")
            {
                reg.Show();
            }
            else
            {
                MessageBox.Show("CLAVE INCORRECTA");
                return;
            }
        }
    }
}
