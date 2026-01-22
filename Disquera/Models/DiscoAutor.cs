namespace Disquera.Models
{
    public class DiscoAutor
    {
        public int idDisco { get; set; }
        public int idAutor { get; set; }

        public Disco Disco { get; set; }
        public Autor Autor { get; set; }
    }
}
