using System.ComponentModel.DataAnnotations;

namespace APIGPT.Models
{
    public class Libro
    {
        public Guid Id { get; set; }
        [Required]      
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public bool Disponible { get; set; }
    }
}
