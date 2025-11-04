using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_Orders_System
{
    internal class RestaurantApp : Menu
    {
        public Menu menu;
        public Order? currentOrder;
        public bool exit;

        public RestaurantApp()
        {
            menu = new();
            currentOrder = new();
            exit = false;

        }

        public void Run()
        {
            while (!exit)
            {
                Console.WriteLine("-------------------------");
                Console.WriteLine("==> MAIN MENU <==");
                Console.WriteLine("1. Show Menu And Add Item to Order");
                Console.WriteLine("2. View Current Order");
                Console.WriteLine("3. Save Order & Exit");
                Console.WriteLine("-------------------------");
                Console.Write("Please enter your choice: _");

                int x = int.Parse(Console.ReadLine());

                if (x == 1) ShowMenuAndAddToOrder();
                else if (x == 2) ViewCurrentOrder();
                else if (x == 3) SaveAndExit();
                else Console.WriteLine("Pls enter number in range (1,2,3)");

            }
        }



        public void ShowMenuAndAddToOrder()
        {
            ShowMenu();
            bool ch = true;
            while (ch)
            {
                Console.Write("•Please enter the item number to add to your order: ");
                int num = int.Parse(Console.ReadLine());
                Console.Write("•Enter quantity:");
                int quantity = int.Parse(Console.ReadLine());
                MenuItem? item = FindItemById(num);
                if (item == null)
                {
                    Console.WriteLine("");
                }
                else
                {
                    ch = false;
                    currentOrder.AddItem(item, quantity);
                    Console.WriteLine($"{quantity} x {item.Name} added to your order successfully!");
                    Console.WriteLine("-------------------------------");
                    Console.WriteLine();
                }
            }
        }

        public void ViewCurrentOrder()
        {
            Console.WriteLine("===> CURRENT ORDER <===");
            foreach (var item in currentOrder.Items)
            {
                Console.WriteLine($"{item.Quantity} x {item.Item.Name} {item.GetTotalPrice()}");
            }
            Console.WriteLine($"•Total: {currentOrder.GetTotalPrice()} EGP");
            Console.WriteLine("-------------------------------");

        }

        public void SaveAndExit()
        {
            if (currentOrder == null)
            {
                Console.WriteLine("Your order is empty.");
                Console.Write("DO you want to EXIT any way => y/n  : _");
                string s = Console.ReadLine();
                if (s == "y")
                {
                    Console.WriteLine("EXIT program sucssful");
                    exit = true;
                }
                else if (s == "n") { }
                else
                {
                    Console.WriteLine("Incorrect input pls try again.");
                    SaveAndExit();
                }
            }
            else
            {
                Console.WriteLine("Order Saved Sucssfully");
                Console.WriteLine("EXIT program sucssfuly");
                exit = true;
            }
        }


    }
}
