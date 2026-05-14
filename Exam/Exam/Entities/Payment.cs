using ECommerceManagementSystem.Enums;

namespace ECommerceManagementSystem.Entities
{
    public class Payment
    {
        public int Id { get; set; }
        public PaymentStatus Status { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public int? OrderId { get; set; }
        public Order? Order { get; set; }
        public bool IsDeleted { get; set; } = false;


        public override string ToString()
        {
            return $"Payment Id: {Id}, Status: {Status}, Amount: {Amount}, Payment Date: {PaymentDate}, Order Id: {OrderId}";
        }
    }

  
}