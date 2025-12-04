namespace BankTransactions
{
    public class BankTransaction
    {
        public DateTime TransactionDate { get; }
        public decimal Amount { get; }
        public string TransactionType { get; }

        public BankTransaction(decimal amount)
        {
            TransactionDate = DateTime.Now;
            Amount = amount;
            TransactionType = amount >= 0 ? "Пополнение" : "Снятие";
        }

        public void DisplayInfo()
        {
            string operationType = Amount >= 0 ? "Пополнение" : "Снятие";
            Console.WriteLine($"  {TransactionDate:dd.MM.yyyy HH:mm:ss} | {operationType} | {Math.Abs(Amount)}");
        }
    }
}
