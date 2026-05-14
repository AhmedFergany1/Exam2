namespace ECommerceManagementSystem.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        public ICollection<Product> Products { get; set; } = new HashSet<Product>();

        public override string ToString()
        {
            return $"Category: Id={Id}, Name={Name}, CreatedAt={CreatedAt}";
        }
    }

  
}