using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_Orders_System
{
    internal class MenuItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }


        public MenuItem() { }

        public MenuItem(int itemId, String itemName, double itemPrice)
        {
            Id = itemId;
            Name = itemName;
            Price = itemPrice;
        }
    }
}
