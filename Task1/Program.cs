using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<decimal, int> cart = new Dictionary<decimal, int>();

            cart[(decimal)1299.9] = 4;
            cart[(decimal)2499.9] = 1;
            cart[(decimal)666.0] = 6;
            cart[(decimal)1000.0] = 5;

            //Вычисление стоимости старым методом
            Console.WriteLine("Вычисление стоимости корзины методом до рефакторинга:");
            new ShoppingCartService().CalculateTotalPriceWithQuantities("Regular", cart);

            //Вычисление стоимости новым методом
            Console.WriteLine("Вычисление стоимости корзины после рефакторинга:");
            new ShoppingCartServiceRef().CalculateTotalPriceWithQuantities("Regular", cart);

            Console.ReadKey();
        }
    }
}
