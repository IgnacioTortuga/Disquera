namespace Disquera.Models
{
    public class Disco
    {
        public int idDisco { get; set; }
        public string titulo { get; set; }
        public int anyo { get; set; }

        public List<DiscoAutor> discosAutores { get; set; } = new();
        public List<DiscoCancion> discosCanciones { get; set; } = new();
    }
}
