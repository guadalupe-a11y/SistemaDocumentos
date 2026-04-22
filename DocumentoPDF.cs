using System;

public class DocumentoPDF : IDocumento
{
    public void Crear()
    {
        Console.WriteLine("Creando documento PDF con formato y estilos avanzados...");
    }

    public void Abrir()
    {
        Console.WriteLine(" Abriendo documento PDF en visor compatible...");
    }

    public void Guardar(string nombreArchivo)
    {
        Console.WriteLine($"Guardando documento como: {nombreArchivo}.pdf");
    }

    public string ObtenerTipo() => "PDF";
}