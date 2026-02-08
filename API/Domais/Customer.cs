namespace Api.Domais
{
    public class Customer
    {
        public Guid CustomerId { get; protected set; }
        public Customer()
        {
                CustomerId = Guid.NewGuid();    
        }
    }
}
