namespace PaymentSystem
{
    public class PaymentMethod
    {
        private decimal balance;

        public decimal Balance { get { return balance; } protected set { balance = value; } }

        public PaymentMethod(decimal initialBalance)
        {
            balance = initialBalance;
        }

        public virtual bool Charge(decimal amount)
        {
            if (balance >= amount)
            {
                balance -= amount;
                return true;
            }
            return false;
        }
    }
}
