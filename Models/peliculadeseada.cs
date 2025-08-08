using System.ComponentModel.DataAnnotations;

namespace tarea2_brandon.Models
{
    public class PeliculaDeseada
    {
        [Required]
        public string Titulo { get; set; }

        [Required]
        public string Director { get; set; }

        [Required]
        public string CategoriaDeseada { get; set; }
    }
}
