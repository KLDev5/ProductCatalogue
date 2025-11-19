using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProductCatalogue.Web.Data; // adjust to your namespace
using ProductCatalogue.Web.Models;
using ProductCatalogue.Web.Services;

namespace ProductCatalogue.Web.Pages.Products
{
    public class ProductDetailsModel : PageModel
    {
        private readonly AppDBContext _context;
        private readonly ServiceBusService _serviceBus;

        public ProductDetailsModel(AppDBContext context, ServiceBusService serviceBus)
        {
            _context = context;
            _serviceBus = serviceBus;

        }

        // Property to store product details
        [BindProperty]
        public Order Order { get; set; }
        public Product Product { get; set; }

        public IActionResult OnGet(int id)
        {
            // Get product by id
            Product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (Product == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostInsertOrderAsync()
        {
            try
            {
                ModelState.Remove("Product");
                if (!ModelState.IsValid)
                    return Page();
                Product = _context.Products.FirstOrDefault(p => p.Id == Order.ProductId);
                if (Product != null)
                {
                    Order.Product = Product;
                }
                // Insert the order
                _context.Orders.Add(Order);
                await _context.SaveChangesAsync();

                var orderMessage = new
                {
                    OrderId = Order.Id,
                    UserId = Order.UserId,
                    ProductId = Order.ProductId,
                    Quantity = Order.Quantity,
                    Status = Order.Status,
                    CreatedAt = Order.CreatedAt
                };

                // Send to Service Bus
                await _serviceBus.SendMessageAsync(orderMessage);


                TempData["Message"] = "Order placed successfully!";
                return RedirectToPage("/Products/Index");
            }
            catch (Exception ex)
            {
                // Log the exception (not shown here for brevity)
                TempData["Message"] = "An error occurred while placing the order.";
                return Page();
            }
        }
    }
}
