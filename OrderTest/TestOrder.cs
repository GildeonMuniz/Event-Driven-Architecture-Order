using Api.Domais;
using Api.Enums;
using Api.Utils;
using Xunit;

namespace OrderTest
{
    public sealed class TestOrder
    {
        [Fact]
        public void WhenCreate_ShouldInializeWithPending_AndCustomer()
        {
            var customer = CreateCustomer();
            var order = new Order(customer);
            Assert.Equal(OrderStatus.Pending, order.OrderStatus);
            Assert.Same(customer, order.Customer);

        }
        [Fact]
        public void WhenCreateListOrderItems_ShouldInializeWithEmptyList()
        {
            var customer = CreateCustomer();
            var order = new Order(customer);
            Assert.Empty(order.OrderItems);
        }

        [Fact]
        public void AddItems_ShouldAddItemsToOrder()
        {
            // Arrange
            var customer = CreateCustomer();
            var order = new Order(customer);
                       
            var productId1 = Guid.NewGuid();
            var productId2 = Guid.NewGuid();    

            // Act
            order.AddItem(productId: productId1, quantity: new OrderQuantity(2), price: new Price(10.0m));

            order.AddItem(productId: productId2, quantity: new OrderQuantity(4), price: new Price(15.25m));


            // Assert
            Assert.Equal(2,order.OrderItems.Count());

            var orderItem1 = order.OrderItems.Single(x=> x.ProductId == productId1);   

            Assert.Equal(productId1, orderItem1.ProductId);
        }

        private Customer CreateCustomer()
            => new Customer();
    }
}
