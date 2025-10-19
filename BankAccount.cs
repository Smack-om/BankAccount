using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountClass
{
    internal class BankAccount
    {
        private string owner;
        private double balance;

        public string Owner
        {
            get { return owner; }
            set { owner = value; }
        }

        public double Balance
        {
            get { return balance; }
            set
            {
                if (value >= 0)
                {
                    balance = value;
                }
                else
                {
                    Console.WriteLine("Баланс не может быть меньше 0!");
                    balance = 0;
                }
            }
        }
        public BankAccount(string owner, int balancce)
        {
            this.Owner = owner;
            this.Balance = balancce;
        }
        public void Deposit(double summ)
        {
            if (summ > 0)
            {
                balance += summ;
                Console.WriteLine($"{owner}, баланс: {balance}");
            }
        }
        public void Withdraw(double summ)
        {
            if (balance >= summ && summ > 0)
            {
                balance -= summ;
                Console.WriteLine($"{owner}, баланс: {balance}");
            }
            else
            {
                Console.WriteLine("Недостаточно средств");
            }
        }
    }
}
