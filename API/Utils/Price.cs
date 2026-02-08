namespace Api.Utils
{
    public sealed record Price
    {
        public decimal Value { get; }

        public Price(decimal value)
        {
            Value = ValidatePrice(value);
        }

        private decimal ValidatePrice(decimal value)
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Price must be greater than zero.");
            return value;
        }
    }
}
