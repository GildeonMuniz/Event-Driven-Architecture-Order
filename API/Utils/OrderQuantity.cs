namespace Api.Utils
{
    public sealed record OrderQuantity
    {
        public decimal Value { get; }

        public OrderQuantity(decimal value)
        {
            Value = ValidatePOrderQuantity(value);
        }

        private decimal ValidatePOrderQuantity(decimal value)
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Price must be greater than zero.");
            return value;
        }
    }
}
