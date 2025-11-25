namespace Task1
{
    public class BankAccount
    {
        private string accountNumber;
        private double balance;

        public BankAccount(string accountNumber, double initialBalance)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                throw new ArgumentException("Account number required.");

            if (initialBalance <= 0)
                throw new ArgumentException("Initial balance must be > 0");

            this.accountNumber = accountNumber;
            this.balance = initialBalance;
        }

        public string AccountNumber => accountNumber;

        public double Balance
        {
            get => balance;
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("Balance must stay above 0.");
                balance = value;
            }
        }

        public void Deposit(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be positive");

            balance += amount;
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be positive");

            if (amount > balance)
                throw new ArgumentException("Insufficient funds");

            balance -= amount;
        }
    }
}
