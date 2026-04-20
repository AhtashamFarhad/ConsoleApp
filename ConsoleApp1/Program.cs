using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using static ConsoleApp1.Program;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var U1 = new User();
            var U2 = new User();
            U1.Name = "Ahtasham";
            U1.Email = "ahtasham@gmil";
            U1.Password = "Ahtasham112";
            U2.Name = "sham";
            U2.Email = "sham@gmil";
            U2.Password = "sham112";
            var users = new List<User>();
            users.Add(U1);
            users.Add(U2);
            shopping shop = new shopping();
            shop.AddToCart("Shoes");
            shop.AddToCart("T-Shirt");
            shop.AddToCart("Watch");

            shop.ShowCart();
        

            while (true)
            {
                var loginUser = Login(users);
                MaintanceBalance(loginUser);
            }

        }
        
        static void MaintanceBalance(User user)
        {
            Console.WriteLine($"1: Deposite \n2: withdrow \n3: Check Balance \n4: Logout");
            var action = Console.ReadLine();
            if (action == "1")
            {
                Console.WriteLine("Please enter your acmount...");
                var amount = Console.ReadLine();
                try
                {
                    user.BA.Deposit(Convert.ToInt32(amount));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Only use Number");
                }

            }
            else if (action == "2")
            {
                Console.WriteLine("Please enter Your Amount..");
                var amount = Console.ReadLine();
                try
                {
                    user.BA.Withdraw(Convert.ToInt32(amount));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Only use Number");
                }
            }
            else if (action == "3")
            {
                user.BA.CheckBlance();
            }
            else if(action == "4")
            {
                return;
            }
            else
            {
                Console.WriteLine("Action Field");
            }

            MaintanceBalance(user);
        }

        static User Login(List<User> listUsers)
        {
            Console.WriteLine("Enter Your Name");
            var userName = Console.ReadLine();
            bool isExists = false;

            while (string.IsNullOrWhiteSpace(userName) || !isExists)
            {
                if (string.IsNullOrWhiteSpace(userName))
                {
                    Console.WriteLine("Enter Your Name");
                    userName = Console.ReadLine();
                    continue;
                }

                isExists = listUsers.Any(x => x.Name == userName);

                if (!isExists)
                {
                    Console.WriteLine("Enter Your Valid Name");
                    userName = Console.ReadLine();
                }
            }

            Console.WriteLine("Enter Your Password");
            var password = Console.ReadLine();
            bool isPasswordValid = false;

            while (string.IsNullOrWhiteSpace(password) || !isPasswordValid)
            {
                if (string.IsNullOrWhiteSpace(password))
                {
                    Console.WriteLine("Enter Your Password:");
                    password = Console.ReadLine();
                    continue;
                }

                isPasswordValid = listUsers.Any(x => x.Name == userName && x.Password == password);

                if (!isPasswordValid)
                {
                    Console.WriteLine("Wrong Password, Try Again:");
                    password = Console.ReadLine();
                }
            }

            Console.WriteLine("Login Successful Welcome " + userName);
            return listUsers.FirstOrDefault(x => x.Name == userName && x.Password == password);
        }


        public class User
        {
            public User()
            {
                BA = new Bank();

            }

            public string Name { get; set; }
            public string Password { get; set; }
            public string Email { get; set; }
            public Bank BA { get; set; }
            public void UserInfo()
            {
                Console.WriteLine(Name);
                Console.WriteLine(Password);
                Console.WriteLine(Email);
            }

        }
        public class Bank
        {
            private int Balance { get; set; }
            public void CheckBlance()
            {
                Console.WriteLine($"Balance: {Balance}");
            }
            public void Withdraw(int amount)
            {
                if (amount > Balance)
                {
                    Console.WriteLine("Your Balance is Nakafi");
                }
                else
                {
                    Balance = Balance - amount;
                    Console.WriteLine($"Your Balance:{Balance} \nYour Deposit Amount {amount}");
                }

            }
            public void Deposit(int amount)
            {
                Balance += amount;
                Console.WriteLine($"Your Balance:{Balance} \nYour Deposit Amount {amount}");
            }

        }
    }
}


