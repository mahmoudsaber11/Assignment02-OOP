using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class BankAccount
    {
        public string? AccountNumber
        {
             get; private set;
        }

        public double Balance { get; private set; }

        public void Deposit(double amount)
        {
            if(amount > 0)
            {
                Balance += amount;
            }
            else
            {
                Console.WriteLine("Error: Deposit amount must be positive.");
            }

        }

        public void Withdraw(double amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
            }

            else
            {
                Console.WriteLine("Error: Insufficient funds.");
            }
        }
        public bool HasSufficientFunds(double amount)
        {
            return amount <= Balance;

        }
        public void TransferTo(BankAccount target, double amount)
        {
            if (HasSufficientFunds(amount))
            {
                Withdraw(amount);
                target.Deposit(amount);
            }
            else
            {
                Console.WriteLine("Error: Transfer failed due to insufficient funds.");
            }
        }


        private double[] currencyBalances = new double[10];


        public double this[int index]
        {
            get { return currencyBalances[index]; }
            set { currencyBalances[index] = value; }
        }

    }
}
