using CrudProductosRazor.Datos;
using CrudProductosRazor.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CrudProductosRazor.Pages.Productos
{
    public class CrearModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CrearModel(ApplicationDbContext context)
        {
            this._context = context;
        }

        [BindProperty]
        // Esto es para enlazar el modelo Producto con el formulario de la página Razor
        public Producto Producto { get; set; }

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            Producto.FechaCreacion = DateTime.Now;
            _context.Productos.Add(Producto);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
