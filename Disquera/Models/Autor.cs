namespace Disquera.Models
{
    public class Autor
    {
        public int idAutor { get; set; }
        public string nombre { get; set; }
        public List<DiscoAutor> discosAutores { get; set; } = new();
    }
}
