using System;
using System.Collections.Generic;
using System.Text;
using Xunit;
using Api.Utils;
using Api.Domais;

namespace OrderTest
{
    public class OrderItemTest
    {
        [Fact]
        public void CreateOrderItem_ShouldSucceed()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var quantity = new OrderQuantity(5);
            var price = new Price(10.99m);
            // Act
            var orderItem = new OrderItem(productId, quantity, price);
            // Assert
            Assert.NotNull(orderItem);
            Assert.Equal(productId, orderItem.ProductId);
            Assert.Equal(quantity.Value, orderItem.Quantity);
            Assert.Equal(price, orderItem.Price);
        }

        [Fact]
        public void WhenCreateOrderItem_PriceMustBePositive()
        {
            // Arrange
            var productId = Guid.NewGuid();
            var quantity = new OrderQuantity(5);
     
            // Act
            var act =() => new OrderItem(productId, quantity, new Price(-1));
           
            // Assert
            Assert.Throws<ArgumentOutOfRangeException>(act);

        }
    }
}
