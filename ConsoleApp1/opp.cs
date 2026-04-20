using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class shopping
    {
        private List<string> cart = new List<string>();

        public void AddToCart(string item)
        {
            cart.Add(item);
            Console.WriteLine(item + " ADD TO CART");
        }

        public void ShowCart()
        {
            foreach (string item in cart)
            {
                Console.WriteLine("- " + item);
            }
        }
    }
}