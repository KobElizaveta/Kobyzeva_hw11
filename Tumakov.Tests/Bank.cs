using Tumakov_hw11.Bank.Class;
using Tumakov_hw11.Bank.Enum;

namespace Tumakov.Tests
{
    public class Bank
    {
        [Fact]
        public void BankAccountIsAdd()
        {
            BankAccount.ResetNumberInf();
            var bank1 = AddAccount.CreateAccount("Елизавета");
            Assert.Equal("00000000000000000001", bank1);
        }

        [Fact]
        public void BalanceDeposit()
        {
            BankAccount.ResetNumberInf();
            var bank = AddAccount.CreateAccount("Елизавета");
            var acc = AddAccount.GetAccount(bank);
            acc.Deposit((decimal)500);
            Assert.Equal("Владалец: Елизавета; Номер: 00000000000000000001; тип: DepositeAccount; баланс: 500", acc.ToString());
        }

        [Fact]
        public void BalanceWithdrawal()
        {
            BankAccount.ResetNumberInf();
            var bank = AddAccount.CreateAccount("Екатерина", (decimal)1050);
            var acc = AddAccount.GetAccount(bank);
            acc.Withdrawal((decimal)500);
            Assert.Equal("Владалец: Екатерина; Номер: 00000000000000000001; тип: DepositeAccount; баланс: 550", acc.ToString());
        }

        [Fact]
        public void TransferIntoAccounts()
        {
            BankAccount.ResetNumberInf();
            var num1 = AddAccount.CreateAccount("Аврора", (decimal)1000);
            var bank1 = AddAccount.GetAccount(num1);
            var num2 = AddAccount.CreateAccount("Виолетта", (decimal)1500);
            var bank2 = AddAccount.GetAccount(num2);
            bank1.Transfer(bank2, (decimal)100);
            Assert.Equal("Владалец: Аврора; Номер: 00000000000000000001; тип: DepositeAccount; баланс: 1100", bank1.ToString());
            Assert.Equal("Владалец: Виолетта; Номер: 00000000000000000002; тип: DepositeAccount; баланс: 1400", bank2.ToString());
        }

        [Fact]
        public void NonEqualityAccounts()
        {
            BankAccount.ResetNumberInf();
            var num1 = AddAccount.CreateAccount("Василиса", TypeAccount.CreditAccount, (decimal)1000);
            var bank1 = AddAccount.GetAccount(num1);
            var num2 = AddAccount.CreateAccount("Софья", (decimal)1500);
            var bank2 = AddAccount.GetAccount(num2);
            var result = bank1 != bank2;
            Assert.Equal(true, result);
        }

        [Fact]
        public void NonEqualityAccounts2()
        {
            BankAccount.ResetNumberInf();
            var num1 = AddAccount.CreateAccount("Василиса", TypeAccount.CreditAccount, (decimal)1000);
            var bank1 = AddAccount.GetAccount(num1);
            var num2 = AddAccount.CreateAccount("Василиса", TypeAccount.CreditAccount, (decimal)1000);
            var bank2 = AddAccount.GetAccount(num2);
            var result = bank1 != bank2;
            Assert.Equal(false, result);
        }

        [Fact]
        public void EqualityAccounts()
        {
            BankAccount.ResetNumberInf();
            var num1 = AddAccount.CreateAccount("Василиса", TypeAccount.CreditAccount, (decimal)1000);
            var bank1 = AddAccount.GetAccount(num1);
            var num2 = AddAccount.CreateAccount("Софья", (decimal)1500);
            var bank2 = AddAccount.GetAccount(num2);
            var result = bank1 == bank2;
            Assert.Equal(false, result);
        }


        public void EqualityAccounts2()
        {
            BankAccount.ResetNumberInf();
            var num1 = AddAccount.CreateAccount("Софья", (decimal)1500);
            var bank1 = AddAccount.GetAccount(num1);
            var num2 = AddAccount.CreateAccount("Софья", (decimal)1500);
            var bank2 = AddAccount.GetAccount(num2);
            var result = bank1 == bank2;
            Assert.Equal(true, result);
        }
    }
}
