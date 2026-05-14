using ECommerceManagementSystem.Enums;

namespace ECommerceManagementSystem.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public bool IsDeleted { get; set; } = false;

        public int UserId { get; set; }
        public User User { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();
        public ICollection<Product> Products { get; set; } = new HashSet<Product>();
        public Payment Payment { get; set; }

        public override string ToString()
        {
            return $"Order Id: {Id}, Order Date: {OrderDate}, Status: {Status}, User: {User.Name}, Total Items: {OrderItems.Count}";
        }
    }

  
}
