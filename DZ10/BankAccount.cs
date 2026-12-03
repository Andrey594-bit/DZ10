using System;

namespace TumakovLab1
{
    public class BankAccount
    {
        public string AccountNumber { get; }
        public string Owner { get; }
        public decimal Balance { get; private set; }

        internal BankAccount(string accountNumber, string owner, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            Owner = owner;
            Balance = initialBalance;
        }

        internal BankAccount(string accountNumber, string owner)
            : this(accountNumber, owner, 0m) { }
        internal BankAccount(string accountNumber)
            : this(accountNumber, "Неизвестный владелец", 0m) { }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Сумма пополнения должна быть положительной.");
            }
            else
            {
                Balance += amount;
            }
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Сумма снятия должна быть положительной.");
            }
            else if (amount > Balance)
            {
                return false;
            }
            else
            {
                Balance -= amount;
                return true;
            }
        }

        public override string ToString()
        {
           return $"Счёт №{AccountNumber}, владелец: {Owner}, баланс: {Balance:C}";
        }
    }
}