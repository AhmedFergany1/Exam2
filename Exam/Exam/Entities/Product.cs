namespace ECommerceManagementSystem.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }  
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
        public ICollection<Order> Orders { get; set; } = new HashSet<Order>();

        public override string ToString()
        {
            return $"Product: Id={Id}, Name={Name}, Price={Price}, Stock={Stock}, CreatedAt={CreatedAt}, CategoryId={CategoryId}";
        }
    }

  
}