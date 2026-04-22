public class PdfFactory : DocumentoFactory
{
    public override IDocumento CrearDocumento()
    {
        return new DocumentoPDF();
    }
}