namespace Api.Domais
{
    public class Product
    {
        public Guid ProductId { get; protected set; }
        public string Code { get; protected set; } = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
        public string Name { get; protected set; }
        public decimal Price { get; protected set; }

        public string Description { get; protected set; }   

        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;    

        public DateTime UpdatedAt { get; protected set; } = DateTime.UtcNow;    

        public bool IsActive { get; protected set; } = true;    

         

        protected Product() { } 
        public Product(string name, string description)
        {
            ProductId = Guid.NewGuid();
            Name = name;
            Price = 0;  
            Description = description;           
            
        }   


    }
}
