using ProductCatalogue.Function.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductCatalogue.Function.Services
{
    public class HelperClass
    {
        public static string GenerateReceiptText(OrderMessage order)
        {
            return
                        $@"Order Receipt
                ----------------------------
                Order ID: {order.OrderId}
                User ID: {order.UserId}
                Product ID: {order.ProductId}
                Quantity: {order.Quantity}
                Status: {order.Status}
                Created At: {order.CreatedAt}

                Thank you for your order!";
        }
    }
}
