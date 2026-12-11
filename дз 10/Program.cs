using System;
using BankApp; 

class Program
{
    static void Main()
    {
        int a = AccountFactory.CreateAccount();
        int b = AccountFactory.CreateAccount("Иван", 1000m);

        Console.WriteLine($"Созданы счета: {a}, {b}");

        AccountFactory.CloseAccount(b);
        Console.WriteLine($"Счет {b} закрыт");

        Console.ReadLine(); 
    }
}
