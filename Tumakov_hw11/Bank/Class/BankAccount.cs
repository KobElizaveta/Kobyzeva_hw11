using System.Diagnostics;
using Tumakov_hw11.Bank.Enum;

namespace Tumakov_hw11.Bank.Class
{
    public class BankAccount
    {
        private static ulong _accountNumberInf = 1;
        private Queue<BankTransaction> _transactions = new Queue<BankTransaction>();
        internal string Name { get; set; }
        internal string Number { get; }
        internal TypeAccount Type { get; }
        internal decimal Balance { get; set; }

        internal BankAccount(string name, TypeAccount type, decimal balance)
        {
            Name = name;
            Balance = balance;
            Type = type;
            Number = _accountNumberInf++.ToString("D20");
        }

        public BankTransaction this[int index]
        {
            get
            {
                if (index >= 0 || index < _transactions.Count)
                {
                    
                    return _transactions.ToArray()[index];
                }
                throw new IndexOutOfRangeException("Транзакции с данным индексом не существует");
            }
        }

        public static void ResetNumberInf()
        {
            AddAccount.ResetHistoryTransaction();
            _accountNumberInf = 1;
        }

        public void PrintOnConsole()
        {
            Console.WriteLine($"Владалец: {Name}; Номер счета: {Number}\nБаланс: {Balance}\nТип счета: {Type}");
        }

        public bool Deposit(decimal sum)
        {
            Balance += sum;

            BankTransaction newTransaction = new BankTransaction(sum);
            _transactions.Enqueue(newTransaction);

            return true;
        }

        public bool Withdrawal(decimal sum)
        {
            if ((Balance - sum) < 0)
            {
                return false;
            }
            else
            {
                Balance -= sum;

                BankTransaction newTransaction = new BankTransaction(-sum);
                _transactions.Enqueue(newTransaction);

                return true;
            }
        }

        public bool Transfer(BankAccount AccountFrom, decimal sum)
        {
            bool isWithdrawal = AccountFrom.Withdrawal(sum);
            if (isWithdrawal)
            {
                Deposit(sum);

                BankTransaction newTransaction = new BankTransaction(sum);
                _transactions.Enqueue(newTransaction);

                return true;
            }
            return false;
        }

        public void ReadTransaction()
        {
            Console.WriteLine($"Информация о транзакции банка с номером {Number}");
            foreach (BankTransaction transaction in _transactions)
            {
                Console.WriteLine($"Дата: {transaction.Time.ToString()} ; сумма : {transaction.Sum.ToString()}");
            }
        }

        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen()
        {
            Console.WriteLine("(работа атрибута) Детали банковского счета: ");
            Console.WriteLine($"Владелец: {Name}");
            Console.WriteLine($"Номер: {Number}");
            Console.WriteLine($"Тип: {Type}"); 
            Console.WriteLine($"Баланс: {Balance}");
            Console.WriteLine($"Количество транзакций: {_transactions.Count}");
        }

        public override string ToString()
        {
            return $"Владалец: {Name}; Номер: {Number}; тип: {Type}; баланс: {Balance}";
        }

        public static bool operator ==(BankAccount account1, BankAccount account2)
        {
            return account1.Type == account2.Type && account1.Balance == account2.Balance;
        }

        public static bool operator !=(BankAccount account1, BankAccount account2)
        {
            if (account1 is not null && account2 is not null)
            {
                return account1.Type != account2.Type || account1.Balance != account2.Balance;
            }
            return false;
        }

        public override bool Equals(Object obj)
        {
            BankAccount account2 = obj as BankAccount;
            if (account2 != null)
            {
                return account2 == this;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Number, Type, Balance);
        }
    }
}
