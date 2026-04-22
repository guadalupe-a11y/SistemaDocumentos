using System.Xml.Linq;

public class ExcelFactory : DocumentoFactory
{
    public override IDocumento CrearDocumento()
    {
        return new DocumentoExcel();
    }
}