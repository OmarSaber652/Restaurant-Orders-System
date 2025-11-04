using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_Orders_System
{
    internal class Order
    {
        public List<OrderItem> Items;

        public Order()
        {
            Items = new();
        }

        public void AddItem(MenuItem menuItem, int quantity = 1)
        {
            for (int i = 0; i < Items.Count; i++)
            {
                if (menuItem == Items[i].Item)
                {
                    Items[i].Quantity += quantity;
                    return;
                }
            }
            Items.Add(new OrderItem(menuItem, quantity));
        }
        public void ViewOrder()
        {
            Console.WriteLine("No.   Item Name        Qty   Unit Price   Total");
            Console.WriteLine("-----------------------------------------------");
            foreach (var item in Items)
            {
                int i = 1;

                Console.WriteLine($"{i++}     " +
                    $"{item.Item.Name}           " +
                    $"{item.Quantity}     " +
                    $"{item.Item.Price}        " +
                    $"{item.GetTotalPrice}");
            }
            Console.WriteLine($"Total Order Price: {GetTotalPrice()} EGP");
        }
        public double GetTotalPrice()
        {
            double total = 0;
            foreach (var item in Items)
            {
                total += item.GetTotalPrice();
            }
            return total;
        }

        public void ClearOrder()
        {
            Items.Clear();
        }

    }
}
