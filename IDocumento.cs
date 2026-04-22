public interface IDocumento
{
    void Crear();
    void Abrir();
    void Guardar(string nombreArchivo);
    string ObtenerTipo();
}
