using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    public class BankAcc
    {
        private int balance = 1000;
        private  readonly object _locker = new object();

        public void Withdraw(int amount)
        {
            lock (_locker)
            {
                if (balance >= amount)
                {
                    Thread.Sleep(10);
                    balance -= amount;
                    Console.WriteLine($"Остаток: {balance}");

                }
              /*  else if (balance < amount)
                {
                    Console.WriteLine($"Операция невозможна, потому что {balance} < {amount}");
                }*/
            }
        }
    }
}
