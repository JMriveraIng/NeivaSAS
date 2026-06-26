using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeivaSAS
{

    //CLASE CONSTRUCTORA 
    internal class PilaAcueducto
    {
        public Double Factura{get; set;}
        public Double Matricula { get; set; }
        public string MesFacturado { get; set; }
        public string Nombres { get; set; }
        public string Direccion { get; set; }
        public string Estrato { get; set; }
        public string Residencia { get; set; }
        public int MetrosCubicos { get; set; }
        public int totalConsumo { get; set; }
        public string FechaPago { get; set; }

        //CONSTRUCTOR
       
        public PilaAcueducto(Double fact, Double mat, string mes,string nomb,string dir,string estr, string resid, 
            int metros,int TotalC, string fechaP) { 
            Factura = fact;
            Matricula = mat;
            MesFacturado = mes;
            Nombres = nomb;
            Direccion = dir;
            Estrato = estr;
            Residencia = resid;
            MetrosCubicos = metros;
            totalConsumo = TotalC;
            FechaPago = fechaP; 
        }
        
       
     
    }
}
