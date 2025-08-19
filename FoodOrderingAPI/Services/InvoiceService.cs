using FoodOrderingAPI.Models;
using FoodOrderingAPI.Data;

namespace FoodOrderingAPI.Services
{
    public class InvoiceService
    {
        public InvoiceDto GenerateInvoice(Order order)
        {
            var items = order.Items.Select(oi =>
            {
                var food = DataStore.FoodItems.First(f => f.Id == oi.FoodItemId);
                return new InvoiceItemDto
                {
                    FoodItem = food.Name,
                    Quantity = oi.Quantity,
                    Price = food.Price,
                    Total = food.Price * oi.Quantity };
            }).ToList();

            return new InvoiceDto
            {
                OrderId = order.Id,
                InvoiceItems = items,
                Subtotal = order.TotalAmount,
                Discount = order.Discount,
                FinalAmount = order.TotalAmount - order.Discount,
                PaymentMode = order.PaymentMode,
                DeliveryPartner = order.DeliveryPartner
            };
        }
    }
}
