using System;

public class DocumentoExcel : IDocumento
{
    public void Crear()
    {
        Console.WriteLine(" Creando hoja de cálculo Excel con fórmulas y gráficos...");
    }

    public void Abrir()
    {
        Console.WriteLine(" Abriendo documento Excel en Microsoft Excel...");
    }

    public void Guardar(string nombreArchivo)
    {
        Console.WriteLine($" Guardando documento como: {nombreArchivo}.xlsx");
    }

    public string ObtenerTipo() => "Excel";
}