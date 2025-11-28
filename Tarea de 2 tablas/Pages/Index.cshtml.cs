using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tarea_de_2_tablas.DATA;
using Tarea_de_2_tablas.Model;

namespace Tarea_de_2_tablas.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDBContext _context;

        public IndexModel(AppDBContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Usuario Usuario { get; set; } = new();

        public List<Usuario> ListaUsuarios { get; set; } = new();

        public async Task OnGetAsync()
        {
            ListaUsuarios = await _context.Usuarios
                .Include(u => u.GeneroRel)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync();
                return Page();
            }

            // Insertar usuario
            _context.Usuarios.Add(Usuario);
            await _context.SaveChangesAsync();

            // Insertar género con el mismo valor que sexo
            var genero = new Genero
            {
                TipoGenero = Usuario.sexo,
                IdUsuario = Usuario.IdUsuario
            };

            _context.Generos.Add(genero);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}