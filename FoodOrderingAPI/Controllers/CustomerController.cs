using Microsoft.AspNetCore.Mvc;
using FoodOrderingAPI.Services;
using FoodOrderingAPI.Data;
using FoodOrderingAPI.Models;

namespace FoodOrderingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly MenuService _menuService;
        private readonly OrderService _orderService;
        private readonly InvoiceService _invoiceService;

        public CustomerController()
        {
            _menuService = new MenuService();
            _orderService = new OrderService();
            _invoiceService = new InvoiceService();
        }

        [HttpGet("menu")]
        public IActionResult GetMenu()
        {
            var menu = _menuService.GetMenu();
            return Ok(menu);
        }

        [HttpPost("order")]
        public IActionResult PlaceOrder([FromBody] OrderRequest request)
        {
            if (request == null || request.Items == null || !request.Items.Any())
            {
                return BadRequest("Invalid order request.");
            }

            var order = _orderService.PlaceOrder(request.Items, request.PaymentMode);
            var invoice = _invoiceService.GenerateInvoice(order);

            return Ok(invoice);
        }

        [HttpGet("invoice/{id}")]
        public IActionResult GetInvoice(int id)
        {
            var order = _orderService.GetOrderById(id);
            if (order == null)
            {
                return NotFound("Order not found.");
            }

            var invoice = _invoiceService.GenerateInvoice(order);
            return Ok(invoice);
        }
    }

    public class OrderRequest
    {
        public List<OrderItem> Items { get; set; }
        public string PaymentMode { get; set; } // cash or upi
    }
}
