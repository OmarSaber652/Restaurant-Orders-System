using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Restaurant_Orders_System
{
    internal class Menu
    {
        public List<MenuItem> menuItems;

        public Menu()
        {
            menuItems = new();
            LoadFromjson();
        }

        public void LoadFromjson()
        {
            string jsonString = File.ReadAllText("menu.json");
            var Items = JsonSerializer.Deserialize<List<MenuItem>>(jsonString);
            menuItems = Items;
            Console.WriteLine($"Menu loaded successfully! ({menuItems.Count} items)");
        }

        public void ShowMenu()
        {
            Console.WriteLine("===> Menu <===");
            for (int i = 0; i < menuItems.Count(); i++)
            {
                Console.WriteLine($"{i + 1}. {menuItems[i].Name} : {menuItems[i].Price} EGP");
            }
            Console.WriteLine("==============");
        }

        public MenuItem? FindItemById(int id)
        {
            foreach (var item in menuItems)
            {
                if (id == item.Id)
                {
                    return item;
                }
            }
            return null;
        }



    }
}
