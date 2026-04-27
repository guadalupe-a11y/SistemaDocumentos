using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public interface ISistemaFacturacion
    {
        void GenerarFactura(string cliente, double monto);
    }

}

