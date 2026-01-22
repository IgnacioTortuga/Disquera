namespace Disquera.Models
{
    public class Cancion
    {
        public int idCancion { get; set; }
        public string titulo { get; set; }
        public int duracion { get; set; }
        public List<DiscoCancion> discosCanciones { get; set; } = new();
    }
}
