using System;

namespace HotelDashboard.Domain.ValueObjects
{
    /// <summary>
    /// Money value object with currency support
    /// Green Computing: Optimized decimal operations
    /// </summary>
    public record Money
    {
        public decimal Amount { get; }
        public string Currency { get; }
        
        public Money(decimal amount, string currency = "USD")
        {
            if (amount < 0)
                throw new ArgumentException("Amount cannot be negative", nameof(amount));
            if (string.IsNullOrWhiteSpace(currency))
                throw new ArgumentException("Currency is required", nameof(currency));
                
            Amount = Math.Round(amount, 2); // Always round to 2 decimal places
            Currency = currency.ToUpperInvariant();
        }
        
        public static Money Zero(string currency = "USD") => new(0, currency);
        
        public static Money operator +(Money left, Money right)
        {
            if (left.Currency != right.Currency)
                throw new InvalidOperationException("Cannot add money with different currencies");
                
            return new Money(left.Amount + right.Amount, left.Currency);
        }
        
        public static Money operator -(Money left, Money right)
        {
            if (left.Currency != right.Currency)
                throw new InvalidOperationException("Cannot subtract money with different currencies");
                
            return new Money(left.Amount - right.Amount, left.Currency);
        }
        
        public static Money operator *(Money money, decimal multiplier)
        {
            return new Money(money.Amount * multiplier, money.Currency);
        }
        
        public static Money operator /(Money money, decimal divisor)
        {
            if (divisor == 0)
                throw new DivideByZeroException("Cannot divide by zero");
                
            return new Money(money.Amount / divisor, money.Currency);
        }
        
        public static bool operator >(Money left, Money right)
        {
            if (left.Currency != right.Currency)
                throw new InvalidOperationException("Cannot compare money with different currencies");
                
            return left.Amount > right.Amount;
        }
        
        public static bool operator <(Money left, Money right)
        {
            if (left.Currency != right.Currency)
                throw new InvalidOperationException("Cannot compare money with different currencies");
                
            return left.Amount < right.Amount;
        }
        
        public override string ToString() => $"{Amount:C} {Currency}";
    }
}
