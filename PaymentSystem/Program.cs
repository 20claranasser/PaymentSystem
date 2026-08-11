namespace PaymentSystem
{
    internal class Program
    {
        public static void ProcessPayment(PaymentMethod paymentMethod, decimal amount)
        {
            string typeName = paymentMethod.GetType().Name;
            bool success = paymentMethod.Charge(amount);

            if (success)
            {
                // Changed :C to $ followed by :0.00 to show the negative sign
                Console.WriteLine($"[{typeName}] Charge of ${amount:0.00} successful. Remaining Balance: ${paymentMethod.Balance:0.00}");
            }
            else
            {
                Console.WriteLine($"[{typeName}] Charge of ${amount:0.00} failed. Remaining Balance: ${paymentMethod.Balance:0.00}");
            }
        }
        static void Main(string[] args)
        {
            CreditCard creditCard = new CreditCard(500, 300);
            ProcessPayment(creditCard, 700);
            
            DebitCard myDebitCard = new DebitCard(500);
            ProcessPayment(myDebitCard, 700);
        }

    }
}
