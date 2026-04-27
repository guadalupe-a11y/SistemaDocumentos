using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public class FacturacionAdapter : ISistemaFacturacion
    {
        private readonly FacturacionAntigua FacturacionAntigua;
        public FacturacionAdapter(FacturacionAntigua facturacionAntigua)
        {
            FacturacionAntigua = facturacionAntigua;
        }
        public void GenerarFactura(string cliente, double monto)
        {
            FacturacionAntigua.RealizarCalculo(monto, cliente);
        }
    }
}
