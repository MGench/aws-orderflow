namespace OrderApi.Models
{
    public class Order
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; } = "Pending";
    }
}
