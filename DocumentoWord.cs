using System;

public class DocumentoWord : IDocumento
{
    public void Crear()
    {
        Console.WriteLine(" Creando documento Word con formato de texto, tablas e imágenes...");
    }

    public void Abrir()
    {
        Console.WriteLine("Abriendo documento Word en Microsoft Word...");
    }

    public void Guardar(string nombreArchivo)
    {
        Console.WriteLine($" Guardando documento como: {nombreArchivo}.docx");
    }

    public string ObtenerTipo() => "Word";
}