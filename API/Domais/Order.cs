using Api.Enums;
using Api.Utils;

namespace Api.Domais
{
    public class Order
    {
        public Guid Id { get; protected set; }
        public DateTime CreateDate { get; protected set; }

        public OrderStatus OrderStatus { get; protected set; }

        public Customer Customer { get; protected set; }

        public Guid CustomerId { get; protected set; }

        public List<OrderItem> OrderItems { get; protected set; } = [];

        protected Order() { }

        public Order(Customer customer)
        {
            Id = Guid.NewGuid();
            CreateDate = new DateTime();
            OrderStatus = OrderStatus.Pending;
            Customer = customer;
            CustomerId = customer.CustomerId;
        }

        public void AddItem(Guid productId,OrderQuantity quantity, Price price)
        {
            var orderItem = new OrderItem(productId, quantity, price);  
            OrderItems.Add(orderItem);
        }   
    }
}
