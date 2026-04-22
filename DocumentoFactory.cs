using System;
using System.Xml.Linq;

public abstract class DocumentoFactory
{
    // Este es el Factory Method
    public abstract IDocumento CrearDocumento();

    // Método que usa el Factory Method (Template Method)
    public void GenerarDocumento(string nombreArchivo)
    {
        IDocumento documento = CrearDocumento();   // ← Aquí se crea el producto

        Console.WriteLine($"\n Generando documento de tipo: {documento.ObtenerTipo()}");
        documento.Crear();
        documento.Guardar(nombreArchivo);
        documento.Abrir();

        Console.WriteLine("Documento procesado correctamente.\n");
    }
}