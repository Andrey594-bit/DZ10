using System;
using System.Collections;
using TumakovLab2;

namespace TumakovLab2
{
    public class BankAccountFactory
    {
        private readonly Hashtable _accounts = new Hashtable();

        public string CreateAccount(string accountNumber, string owner, decimal initialBalance)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                throw new ArgumentException("Номер счёта не может быть пустым.");
            }
            else if (_accounts.ContainsKey(accountNumber))
            {
                throw new InvalidOperationException($"Счёт с номером {accountNumber} уже существует.");
            }
            else
            {
                var account = new BankAccount(accountNumber, owner, initialBalance);
                _accounts[accountNumber] = account;
                return account.AccountNumber;
            }
        }

        public string CreateAccount(string accountNumber, string owner)
        {
            return CreateAccount(accountNumber, owner, 0m);
        }

        public string CreateAccount(string accountNumber)
        {
            return CreateAccount(accountNumber, "Неизвестный владелец", 0m);
        }

        public BankAccount GetAccount(string accountNumber)
        {
            if (!_accounts.ContainsKey(accountNumber))
            {
                throw new KeyNotFoundException($"Счёт {accountNumber} не найден.");
            }
            else
            {
                return (BankAccount)_accounts[accountNumber];
            }
        }

        public bool CloseAccount(string accountNumber)
        {
            if (!_accounts.ContainsKey(accountNumber))
            {
                return false;
            }
            else
            {
                _accounts.Remove(accountNumber);
                return true;
            }
        }

        public int Count
        {
            get
            {
                return _accounts.Count;
            }
        }
    }
}