using CrudProductosRazor.Datos;
using CrudProductosRazor.Modelos;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CrudProductosRazor.Pages.Productos
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            this._context = context;
        }

        public IList<Producto> productos { get; set; }

        public async Task OnGet()
        {
            productos = await _context.Productos.ToListAsync();
        }
    }
}
