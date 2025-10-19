using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount("Иван", 1000);
            account.Deposit(500);
            account.Withdraw(1000);
        }
    }
}
