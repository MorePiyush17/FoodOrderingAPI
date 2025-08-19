namespace FoodOrderingAPI.Models
{
    public class InvoiceItemDto
    {
        public string FoodItem { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Total { get; set; }
    }
    public class InvoiceDto
    {
        public List<InvoiceItemDto> InvoiceItems { get; set; } = new List<InvoiceItemDto>();
        public int OrderId { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal FinalAmount { get; set; }
        public string PaymentMode { get; set; }
        public string DeliveryPartner { get; set; }


    }

}
