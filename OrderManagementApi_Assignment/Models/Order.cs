using System.Text.Json.Serialization;

namespace OrderManagementApi_Assignment.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount => Quantity * UnitPrice;
        [JsonIgnore]
        public string? UserName { get; set; }

    }
}
