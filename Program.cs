using System;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

namespace MyApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            BankACCT acct = new BankACCT(10);
            Thread[] threads = new Thread[15];

            Thread.CurrentThread.Name = "main";

            for (int i = 0; i < 15; i++)
            {
                Thread t = new Thread(new ThreadStart(acct.IssueWithdraw));
                t.Name = i.ToString();
                threads[i] = t;

            }
            Console.WriteLine("Those threads are created!");

            for (int i = 0; i < 15; i++)
            {
                Console.WriteLine("Thread {0} Alive : {1}", threads[i].Name, threads[i].IsAlive);
                threads[i].Start();
                Console.WriteLine("Thread {0} Alive : {1}", threads[i].Name, threads[i].IsAlive);
            }

            Console.WriteLine("Current Priority : {0}", Thread.CurrentThread.Priority);
            Console.WriteLine("Thread {0} Ending", Thread.CurrentThread.Name);
            Console.ReadLine();


        }

    }
}

class BankACCT
{
    private object acctLock = new object();
    double Balance { set; get; }

    public BankACCT(Double bal)
    {

        Balance = bal;
    }

    public double Withdraw(double amt)
    {
        lock (acctLock)
        {
            if ((Balance - amt) < 0)
            {
                Console.WriteLine($"Sorry ${Balance} in Account");
                return Balance;
            }

            if (Balance >= amt)
            {
                Console.WriteLine("Removed {0} and {1} left in Account", amt, (Balance - amt));
                Balance -= amt;
            }
            return Balance;
        }
    }
    public void IssueWithdraw()
    {
        Withdraw(1);
    }

}