using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    public class ShoppingCartServiceRef
    {
        public decimal CalculateTotalPrice(string customerType, decimal baseTotal)
        {
            decimal discount = GetDiscount(customerType, baseTotal);

            decimal finalPrice = baseTotal - discount;

            Console.WriteLine($"Base: {baseTotal}, Discount: {discount}, Final: {finalPrice}");
            return finalPrice;
        }

        public decimal GetDiscount(string customerType, decimal baseTotal)
        {
            decimal discount = 0;

            //Если логика расчета скидки не будет меняться, то можно вместо переключателя использовать словарь, где ключ - уровень клиента, значение - скидка.
            //т.к. для премиума было особое условие, лучше оставить переключатель для проверки уровня пользователя 
            switch (customerType)
            {
                case "Regular":
                    discount = baseTotal * 0.05m;
                    break;
            }


            //Примерчик со словарем
            //var discountDict = new Dictionary<string, decimal>();
            //discountDict.Add("Regular", 0.05m);
            //discount = baseTotal * discountDict[customerType];


            return discount;
        }

        public decimal CalculateTotalPriceWithQuantities(string customerType, Dictionary<decimal, int> itemsWithQuantities)
        {
            decimal totalPrice = 0m;

            foreach (var item in itemsWithQuantities)
                totalPrice += item.Key * item.Value;

            return CalculateTotalPrice(customerType, totalPrice);
        }
    }
}
