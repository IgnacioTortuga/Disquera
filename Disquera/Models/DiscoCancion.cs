namespace Disquera.Models
{
    public class DiscoCancion
    {
        public int idDisco { get; set; }
        public int idCancion { get; set; }
        public Disco Disco { get; set; }
        public Cancion Cancion { get; set; }
    }
}
