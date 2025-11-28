using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tarea_de_2_tablas.Model
{
    public class Genero
    {
        [Key]
        public int IdGenero { get; set; }

        [Column("Genero")] // ← Mapeo explícito a la columna real
        public string? TipoGenero { get; set; }

        public int IdUsuario { get; set; }
        public Usuario? Usuario { get; set; }
    }
}