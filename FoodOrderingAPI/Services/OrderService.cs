using FoodOrderingAPI.Data;
using FoodOrderingAPI.Models;

namespace FoodOrderingAPI.Services
{
    public class OrderService
    {
        private readonly Random random = new Random();
        public Order PlaceOrder(List<OrderItem> orderItems, string paymentMode)
        {
            var order = new Order()
            {
                Id = DataStore.Orders.Count + 1,
                Items = orderItems,
                PaymentMode = paymentMode
            };
            decimal subtotal = 0;
            foreach (var item in orderItems)
            {
                var food = DataStore.FoodItems.FirstOrDefault(f => f.Id == item.FoodItemId);
                if (food != null)
                {
                    subtotal += food.Price * item.Quantity;
                }
            }
            order.TotalAmount = subtotal;

            // Discount
            if (subtotal > 500)
            {
                order.Discount = 100;
            }

            order.TotalAmount = subtotal - order.Discount;

            // Assign agent randomly
            var agents = DataStore.DeliveryAgents;
            if (agents.Any())
            {
                int index = random.Next(agents.Count);
                order.DeliveryPartner = agents[index].Name;
            }
            DataStore.Orders.Add(order);
            return order;
        }
       public Order? GetOrderById(int id)
        {
            return DataStore.Orders.FirstOrDefault(o => o.Id == id);
        }
        public List<Order> GetAllOrders()
        {
            return DataStore.Orders;
        }
    }
}
