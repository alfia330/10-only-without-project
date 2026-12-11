using System;
using System.Collections;

namespace BankApp
{
    internal class BankAccount
    {
        public int Id { get; }
        public string Owner { get; }
        public decimal Balance { get; private set; }

        internal BankAccount(int id, string owner = "Unknown", decimal balance = 0)
        { Id = id; Owner = owner; Balance = balance; }
    }

    public class AccountFactory
    {
        static readonly Hashtable _h = new Hashtable();
        static int _id = 1;

        public static int CreateAccount(string owner = "Unknown", decimal bal = 0)
        { var a = new BankAccount(_id++, owner, bal); _h[a.Id] = a; return a.Id; }

        public static void CloseAccount(int id) => _h.Remove(id);
    }
}
