using System;

namespace WpfApp1.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int? OrderNumber { get; set; }
        public string Articles { get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int? PickupPointId { get; set; }
        public string ClientFullName { get; set; }
        public int? PickupCode { get; set; }
        public string Status { get; set; }
    }
}