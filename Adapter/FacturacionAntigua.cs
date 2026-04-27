using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adapter
{
    public class FacturacionAntigua
    {
        public static void RealizarCalculo(double total, string nombreCliente)
        {
            Console.WriteLine($"[Sistema de Facturacion Antigua]Generando factura para {nombreCliente}");
            double impuesto = total * 0.15; // Simula un cálculo de impuestos
            Console.WriteLine($"[Sistema de Facturacion Antigua] Total con impuestos (15%): {total + impuesto}");
        }
    }
}
