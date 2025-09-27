namespace exepciones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            try
            {
                BankAccount account = new BankAccount("123456789", 1000);
                Console.WriteLine($"i'm going to buy yellow flowers {account.Withdraw(100)}");
                Console.WriteLine($"i'm going to take her to the cinepolis VIp {account.Withdraw(600)}");

            }
            catch (insufficientFundsException ex)
            {
                Console.WriteLine($"custom exceotion caught: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Argument Exception Caught: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General exception Caught: {ex.Message}");
            }
        }
        public class insufficientFundsException : Exception
        {
            public insufficientFundsException() : base("insufficient balance for this operation")
            {
            }
            public insufficientFundsException(string message)
                : base(message)
            {
            }
            public insufficientFundsException(string message, Exception inner)
                : base(message, inner)
            {
            }
        }
        public class BankAccount
        {
            public string AccountNumber { get; set; }
            public decimal Balance { get; private set; }
            public BankAccount(string accountNumber, decimal initialBalance)
            {
                AccountNumber = accountNumber;
                Balance = initialBalance;
            }
            public void Deposit(decimal amount)
            {
                if (amount <= 0)
                {
                    throw new ArgumentException("Deposit amount must be positive.");
                }
                Balance += amount;
            }
            public string Withdraw(decimal amount)
            {
                var originalBalance = Balance;
                if (amount <= 0)
                {
                    throw new ArgumentException("Withdrawal amount must be positive.");
                }
                if (amount > Balance)
                {
                    throw new insufficientFundsException($"Attempted to withdraw {amount}, but only {Balance} is available.");
                }
                Balance -= amount;

                return $"Withdrawal of {amount} for  accunt {AccountNumber}. original balance {originalBalance}, new balance {Balance}";
            }
        }
    }
}
