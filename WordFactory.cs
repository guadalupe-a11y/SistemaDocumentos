public class WordFactory : DocumentoFactory
{
    public override IDocumento CrearDocumento()
    {
        return new DocumentoWord();
    }
}