using System.Reflection.Metadata;

namespace PaymentSystem
{
    public class CreditCard : PaymentMethod
    {
        private decimal limit;

        public decimal Limit { get { return limit; } protected set { limit = value; } }
        public CreditCard(decimal initialBalance, decimal limit) : base(initialBalance)
        {
            Limit = limit;
        }

        public override bool Charge(decimal amount)
        {
            if (Balance - amount >= -Limit)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
    }
}
