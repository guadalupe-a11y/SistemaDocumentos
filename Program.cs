using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("SISTEMA DE DOCUMENTOS\n");

        while (true)
        {
            Console.WriteLine("Seleccione el tipo de documento a crear:");
            Console.WriteLine("1. PDF");
            Console.WriteLine("2. Word");
            Console.WriteLine("3. Excel");
            Console.WriteLine("0. Salir");
            Console.Write("\nOpción: ");

            string opcion = Console.ReadLine();

            if (opcion == "0") break;

            DocumentoFactory factory = null;

            switch (opcion)
            {
                case "1":
                    factory = new PdfFactory();
                    break;
                case "2":
                    factory = new WordFactory();
                    break;
                case "3":
                    factory = new ExcelFactory();
                    break;
                default:
                    factory = null;
                    break;
            }

            if (factory == null)
            {
                Console.WriteLine("Opción inválida. Intente de nuevo.\n");
                continue;
            }

            Console.Write("Ingrese el nombre del archivo (sin extensión): ");
            string nombre = Console.ReadLine() ?? "documento";

            factory.GenerarDocumento(nombre);
        }

        Console.WriteLine("¡Gracias por usar el sistema de documentos!");
    }
}