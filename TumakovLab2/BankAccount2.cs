using System;

namespace TumakovLab2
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
            : this(accountNumber, owner, 0m)
        {
        }

        internal BankAccount(string accountNumber)
            : this(accountNumber, "Неизвестный владелец", 0m)
        {
        }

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

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }
            else if (obj is BankAccount)
            {
                BankAccount other = (BankAccount)obj;
                if (AccountNumber == other.AccountNumber &&
                    Owner == other.Owner &&
                    Balance == other.Balance)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + (AccountNumber != null ? AccountNumber.GetHashCode() : 0);
            hash = hash * 31 + (Owner != null ? Owner.GetHashCode() : 0);
            hash = hash * 31 + Balance.GetHashCode();
            return hash;
        }

        public override string ToString()
        {
            return $"Счёт №{AccountNumber}, владелец: {Owner}, баланс: {Balance:C}";
        }

        public static bool operator ==(BankAccount left, BankAccount right)
        {
            if (ReferenceEquals(left, null) && ReferenceEquals(right, null))
            {
                return true;
            }
            else if (ReferenceEquals(left, null) || ReferenceEquals(right, null))
            {
                return false;
            }
            else
            {
                return left.Equals(right);
            }
        }

        public static bool operator !=(BankAccount left, BankAccount right)
        {
            return !(left == right);
        }
    }
}
