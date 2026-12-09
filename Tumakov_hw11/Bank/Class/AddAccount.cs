using System.Collections;
using Tumakov_hw11.Bank.Enum;

namespace Tumakov_hw11.Bank.Class
{
    public class AddAccount
    {
        private static Hashtable _accounts = new Hashtable();
        private static TypeAccount _typeDefault = TypeAccount.DepositeAccount;
        private static string _nameDefault = "Неизместный пользователь";
        private static decimal _balanceDefault = 0;

        public static string CreateAccount()
        {
            string name = _nameDefault;
            TypeAccount type = _typeDefault;
            decimal balance = _balanceDefault;
            var account = new BankAccount(name, type, balance);
            _accounts.Add(account.Number, account);
            return account.Number;
        }
        public static string CreateAccount(TypeAccount type)
        {
            string name = _nameDefault;
            decimal balance = _balanceDefault;
            var account = new BankAccount(name, type, balance);
            _accounts.Add(account.Number, account);
            return account.Number;
        }

        public static string CreateAccount(string name)
        {
            decimal balance = _balanceDefault;
            TypeAccount type = _typeDefault;
            var account = new BankAccount(name, type, balance);
            _accounts.Add(account.Number, account);
            return account.Number;
        }

        public static string CreateAccount(string name, decimal balance)
        {
            TypeAccount type = _typeDefault;
            var account = new BankAccount(name, type, balance);
            _accounts.Add(account.Number, account);
            return account.Number;
        }
        public static string CreateAccount(string name, TypeAccount type)
        {
            decimal balance = _balanceDefault;
            var account = new BankAccount(name, type, balance);
            _accounts.Add(account.Number, account);
            return account.Number;
        }

        public static string CreateAccount(TypeAccount type, decimal balance)
        {
            string name = _nameDefault;
            var account = new BankAccount(name, type, balance);
            _accounts.Add(account.Number, account);
            return account.Number;
        }

        public static string CreateAccount(string name, TypeAccount type, decimal balance)
        {
            var account = new BankAccount(name, type, balance);
            _accounts.Add(account.Number, account);
            return account.Number;
        }

        public static BankAccount GetAccount(string number)
        {
            if (_accounts.ContainsKey(number))
            {
                return (BankAccount)_accounts[number];
            }
            else
            {
                return null;
            }
        }

        public static void ReadHashtable()
        {
            if (_accounts.Count == 0)
            {
                Console.WriteLine();
                return;
            }

            foreach (DictionaryEntry bank in _accounts)
            {
                BankAccount bankAccount = (BankAccount)bank.Value;
                Console.WriteLine($"{bankAccount.ToString()}");
            }
        }

        public static bool CloseAccount(string number)
        {
            if (_accounts.ContainsKey(number))
            {
                _accounts.Remove(number);
                Console.WriteLine($"Счет {number} закрыт");
                return true;
            }
            else
            {
                Console.WriteLine($"Счет {number} не найден. Выполнить операцию не удалось");
                return false;
            }
        }

        public static void ResetHistoryTransaction()
        {
            _accounts.Clear();
        }
    }
}
