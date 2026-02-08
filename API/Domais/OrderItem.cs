using Api.Utils;

namespace Api.Domais
{
    public class OrderItem
    {
        public Guid OrderItemId { get; protected set; }  
        public Guid ProductId { get; protected set; }

        public decimal Quantity { get; protected set; } 
        public Price Price { get; protected set; }  
        protected OrderItem() { }  

        public OrderItem(Guid productId, OrderQuantity quantity, Price price)
        {
            OrderItemId= new Guid();    
            ProductId = productId;
            Quantity = quantity.Value;
            Price = price;
        }
    }
}
