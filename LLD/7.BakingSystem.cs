using System;
using System.Collections.Generic;

namespace BankingSystemLLD
{
    // ===================== ENUM =====================
    enum TransactionType
    {
        Deposit,
        Withdraw
    }

    // ===================== ENTITIES =====================

    class Customer
    {
        public int CustomerId { get; }
        public string Name { get; }

        public Customer(int id, string name)
        {
            CustomerId = id;
            Name = name;
        }
    }

    class Transaction
    {
        public DateTime Date { get; }
        public decimal Amount { get; }
        public TransactionType Type { get; }

        public Transaction(decimal amount, TransactionType type)
        {
            Date = DateTime.UtcNow;
            Amount = amount;
            Type = type;
        }
    }

    // ===================== ACCOUNT BASE =====================

    abstract class BankAccount
    {
        public string AccountNumber { get; }
        public Customer Owner { get; }
        protected decimal Balance;

        private readonly List<Transaction> _transactions = new();

        protected BankAccount(string accountNumber, Customer owner)
        {
            AccountNumber = accountNumber;
            Owner = owner;
        }

        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Invalid deposit amount");

            Balance += amount;
            _transactions.Add(new Transaction(amount, TransactionType.Deposit));
        }

        public abstract void Withdraw(decimal amount);

        public decimal GetBalance() => Balance;

        public IReadOnlyList<Transaction> GetTransactions()
            => _transactions.AsReadOnly();

        protected void AddWithdrawTransaction(decimal amount)
        {
            _transactions.Add(new Transaction(amount, TransactionType.Withdraw));
        }
    }

    // ===================== ACCOUNT TYPES =====================

    class SavingsAccount : BankAccount
    {
        private const decimal MinimumBalance = 1000;

        public SavingsAccount(string accNo, Customer owner)
            : base(accNo, owner) { }

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Invalid withdraw amount");

            if (Balance - amount < MinimumBalance)
                throw new InvalidOperationException("Minimum balance violation");

            Balance -= amount;
            AddWithdrawTransaction(amount);
        }
    }

    class CurrentAccount : BankAccount
    {
        public CurrentAccount(string accNo, Customer owner)
            : base(accNo, owner) { }

        public override void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Invalid withdraw amount");

            if (amount > Balance)
                throw new InvalidOperationException("Insufficient balance");

            Balance -= amount;
            AddWithdrawTransaction(amount);
        }
    }

    // ===================== SERVICE =====================

    class BankService
    {
        private readonly Dictionary<string, BankAccount> _accounts = new();
        private readonly object _lock = new();

        public void AddAccount(BankAccount account)
        {
            _accounts[account.AccountNumber] = account;
        }

        public void Transfer(string fromAcc, string toAcc, decimal amount)
        {
            if (!_accounts.ContainsKey(fromAcc) || !_accounts.ContainsKey(toAcc))
                throw new Exception("Account not found");

            var source = _accounts[fromAcc];
            var target = _accounts[toAcc];

            lock (_lock)
            {
                source.Withdraw(amount);
                target.Deposit(amount);
            }
        }

        public BankAccount GetAccount(string accNo) => _accounts[accNo];
    }

    // ===================== MAIN =====================

    class Program
    {
        static void Main()
        {
            var customer1 = new Customer(1, "Raghav");
            var customer2 = new Customer(2, "Amit");

            var savings = new SavingsAccount("SAV1001", customer1);
            var current = new CurrentAccount("CUR2001", customer2);

            var bank = new BankService();
            bank.AddAccount(savings);
            bank.AddAccount(current);

            savings.Deposit(5000);
            bank.Transfer("SAV1001", "CUR2001", 2000);

            Console.WriteLine("Final Balances:");
            Console.WriteLine($"Savings: {savings.GetBalance()}");
            Console.WriteLine($"Current: {current.GetBalance()}");

            Console.WriteLine("\nSavings Transactions:");
            foreach (var tx in savings.GetTransactions())
            {
                Console.WriteLine($"{tx.Date} - {tx.Type} - {tx.Amount}");
            }
        }
    }
}
