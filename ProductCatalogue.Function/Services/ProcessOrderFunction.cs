using Azure.Storage.Blobs;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProductCatalogue.Function.Data;
using ProductCatalogue.Function.Models;
using ProductCatalogue.Function.Services;
using System.Text.Json;

namespace ProductCatalog.Functions;

public class ProcessOrderFunction
{
    private readonly ILogger<ProcessOrderFunction> _logger;
    private readonly AppDBContext _db;

    public ProcessOrderFunction(ILogger<ProcessOrderFunction> logger, AppDBContext db)
    {
        _logger = logger;
        _db = db;
    }

   

    [Function("ProcessOrderFunction")]
    public async Task RunAsync(
        [ServiceBusTrigger("order", Connection = "AzureServiceBusConnection")] string message)
    {
        _logger.LogInformation("Received order message: {msg}", message);
       

        var orderMsg = JsonSerializer.Deserialize<OrderMessage>(message,
             new JsonSerializerOptions
             {
                 PropertyNameCaseInsensitive = true
             });
        if (orderMsg == null)
        {
            _logger.LogError("Invalid message format");
            return;
        }

        int orderId = orderMsg.OrderId;

        #region DBprocesses
        // 1. Fetch order
        var order = await _db.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
        if (order == null)
        {
            _logger.LogError($"Order {orderId} not found.");
            return;
        }

        // 2. Set status to Processing
        order.Status = "Processing";
        await _db.SaveChangesAsync();

        _logger.LogInformation("Order moved to Processing");

        // 3. Fetch product
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == order.ProductId);

        if (product == null)
        {
            order.Status = "Failed";
            await _db.SaveChangesAsync();
            _logger.LogError("Product not found → Order failed");
            return;
        }

        // 4. Check stock
        if (product.Stock < order.Quantity)
        {
            order.Status = "Failed";
            await _db.SaveChangesAsync();
            _logger.LogError("Insufficient stock → Order failed");
            return;
        }

        // 5. Reduce stock
        product.Stock -= order.Quantity;

        // 6. Complete order
        order.Status = "Completed";

        await _db.SaveChangesAsync();

        _logger.LogInformation($"Order {order.Id} completed successfully.");
        #endregion

        #region ReceiptGeneration

        // Generate receipt
        var receiptText = HelperClass.GenerateReceiptText(orderMsg);

        // Blob client
        var blobService = new BlobServiceClient(
            Environment.GetEnvironmentVariable("BlobConnectionString"));

        var container = blobService.GetBlobContainerClient("receipts");

        // ensure the container exists (safe to call repeatedly)
        await container.CreateIfNotExistsAsync();

        // file name: receipts/{orderId}.txt
        var blob = container.GetBlobClient($"{orderMsg.OrderId}.txt");

        // upload from memory
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(receiptText));
        await blob.UploadAsync(stream, overwrite: true);

        _logger.LogInformation("Receipt uploaded to Blob Storage: {url}", blob.Uri);

        #endregion
    }
}
