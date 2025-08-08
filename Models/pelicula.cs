namespace tarea2_brandon.Models
{
    public class Pelicula
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;

        public string Director { get; set; }
        public int CategoriaId { get; set; }
    }
}
