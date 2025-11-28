using System.ComponentModel.DataAnnotations;

namespace Tarea_de_2_tablas.Model
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required]
        public string? Nombre { get; set; }

        [Required]
        public string? ApellidoP { get; set; }

        public string? ApellidoM { get; set; }

        [Required]
        [EmailAddress]
        public string? Correo { get; set; }

        [Required]
        public string? sexo { get; set; }

        public Genero? GeneroRel { get; set; }
    }
}