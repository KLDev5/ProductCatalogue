using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProductCatalogue.Web.Data;
using ProductCatalogue.Web.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProductCatalogue.Web.Pages.Orders
{
    public class IndexModel : PageModel
    {
        private readonly AppDBContext _context;

        public IndexModel(AppDBContext context)
        {
            _context = context;
        }

        public IList<Order> Orders { get; set; } = new List<Order>();

        public async Task OnGetAsync()
        {
            Orders = await _context.Orders
                .Include(o => o.Product) 
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }
    }
}
