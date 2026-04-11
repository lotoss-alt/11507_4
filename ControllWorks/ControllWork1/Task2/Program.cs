namespace Task2
{
    class Program
    {
        public static void Main(string[] args)
        {
            BankAccount account = new BankAccount(700);
            account.InsufficientFunds += (sender, e) => Console.WriteLine($"Ошибка: недостаточно средств! Баланс: {e.CurrentBalance}, Запрос: {e.Amount}");
            account.Withdraw(1500);
        }
    }
    public class TransactionEventArgs : EventArgs
    {
        public decimal Amount { get; set; }
        public decimal CurrentBalance { get; set; }
    }
    public class BankAccount
    {
        public decimal Balance { get; private set; }
        
        public event EventHandler<TransactionEventArgs> InsufficientFunds;
        
        public BankAccount(int initialBalance)
        {
            Balance = initialBalance;
        }
        
        public void Withdraw(decimal amount)
        {
            if (amount > Balance)
            {
                InsufficientFunds?.Invoke(this, new TransactionEventArgs
                {
                    Amount = amount,
                    CurrentBalance = Balance
                });
            }
            else
            {
                Balance -= amount;
            }
            
        }
        
        
    }
}