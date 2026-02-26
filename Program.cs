using System.ComponentModel;

namespace Bank
{
    public class Program
    {
        static void Main()
        {
            BankAcc bank = new BankAcc();
            List<Task> tasks = new List<Task>();
            for (int i = 0; i < 10; i++)
            {
                tasks.Add(Task.Run(() => bank.Withdraw(150)));
            }
            Task.WaitAll(tasks.ToArray());
        }
    }
}