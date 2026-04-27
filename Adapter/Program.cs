using Adapter;

class Program
{ static void Main(string[] args)
    {
        FacturacionAntigua SoftwareAntiguo = new FacturacionAntigua();
        ISistemaFacturacion sistemaFacturacion = new FacturacionAdapter(SoftwareAntiguo);
        Console.WriteLine("Iniciando proceso de facturación...");
        sistemaFacturacion.GenerarFactura("Juan Perez", 1500.00);
        Console.WriteLine("Factura generada exitosamente.");
    }
}

