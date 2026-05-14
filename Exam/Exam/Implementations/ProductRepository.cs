using ECommerceManagementSystem.Data;
using ECommerceManagementSystem.Entities;
using ECommerceManagementSystem.Interfaces;


namespace ECommerceManagementSystem.Implementations
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }
    }
}
