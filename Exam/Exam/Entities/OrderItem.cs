namespace ECommerceManagementSystem.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }

        public override string ToString()
        {
            return $"OrderItem Id: {Id}, Quantity: {Quantity}, Product: {Product.Name}, Order Id: {OrderId}";
        }
    }

  
}
