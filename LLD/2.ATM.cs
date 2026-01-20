using System;

namespace ATMDesignPattern
{
    // ---------------- STATE INTERFACE ----------------
    public interface IATMState
    {
        void Login(string passkey);
        void LogOut();
        void ShowBalance();
        void Withdraw(int amount);
    }

    // ---------------- CONTEXT ----------------
    public class ATMStateContext
    {
        public IATMState State { get; private set; }
        public int Balance { get; private set; } = 5000;
        public string Password { get; } = "dc!cmd";

        public ATMStateContext()
        {
            State = new ATMLoggedOffState(this);
        }

        public void SetState(IATMState state)
        {
            State = state;
        }

        // Core operations (used by states)
        public void Debit(int amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                Console.WriteLine($"Withdrawn {amount}. Balance: {Balance}");
            }
            else
            {
                Console.WriteLine("Insufficient funds");
            }
        }

        public void PrintBalance()
        {
            Console.WriteLine($"Current Balance: {Balance}");
        }

        // Public API
        public void Login(string passkey) => State.Login(passkey);
        public void Withdraw(int amount) => State.Withdraw(amount);
        public void ShowBalance() => State.ShowBalance();
        public void LogOut() => State.LogOut();
    }

    // ---------------- LOGGED OFF STATE ----------------
    public class ATMLoggedOffState : IATMState
    {
        private readonly ATMStateContext _atm;

        public ATMLoggedOffState(ATMStateContext atm)
        {
            _atm = atm;
        }

        public void Login(string passkey)
        {
            if (passkey == _atm.Password)
            {
                Console.WriteLine("Login successful");
                _atm.SetState(new ATMLoggedOnState(_atm));
            }
            else
            {
                Console.WriteLine("Invalid password");
            }
        }

        public void Withdraw(int amount)
        {
            Console.WriteLine("Please login first");
        }

        public void ShowBalance()
        {
            Console.WriteLine("Please login first");
        }

        public void LogOut()
        {
            Console.WriteLine("Already logged out");
        }
    }

    // ---------------- LOGGED ON STATE ----------------
    public class ATMLoggedOnState : IATMState
    {
        private readonly ATMStateContext _atm;

        public ATMLoggedOnState(ATMStateContext atm)
        {
            _atm = atm;
        }

        public void Withdraw(int amount)
        {
            _atm.Debit(amount);
        }

        public void ShowBalance()
        {
            _atm.PrintBalance();
        }

        public void LogOut()
        {
            Console.WriteLine("Logging out");
            _atm.SetState(new ATMLoggedOffState(_atm));
        }

        public void Login(string passkey)
        {
            Console.WriteLine("Already logged in");
        }
    }

    // ---------------- PROGRAM ----------------
    class Program
    {
        static void Main09090909090909(string[] args)
        {
            ATMStateContext atm = new ATMStateContext();

            atm.Login("dc!cmd");
            atm.Withdraw(500);
            atm.ShowBalance();
            atm.Withdraw(300);
            atm.LogOut();
            atm.Withdraw(100);
        }
    }
}
