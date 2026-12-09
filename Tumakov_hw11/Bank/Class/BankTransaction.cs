namespace Tumakov_hw11.Bank.Class
{
    public class BankTransaction
    {
        public DateTime Time { get; }
        public decimal Sum { get; }
        public BankTransaction(decimal sum)
        {
            Time = DateTime.Now;
            Sum = sum;
        }
    }
}
