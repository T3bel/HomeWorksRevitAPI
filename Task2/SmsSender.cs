using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Task2
{
    public class SmsSender : INotificationSender
    {
        private bool CheckRecipientNumber(string number)
        {
            string pattern = @"^\+7-\d{3}-\d{3}-\d{4}$";
            return Regex.IsMatch(number, pattern);
        }

        public void Send(string recipient, string message)
        {
            if (CheckRecipientNumber(recipient))
            {
                Console.WriteLine($"SMS для {recipient}: {message}");

            }

            else
            {
                throw new ArgumentException("Введенный номер не соответствует формату");
            }
                
        }
    }
}
