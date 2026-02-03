using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Task2
{
    public class EmailSender : INotificationSender
    {
        private bool CheckEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, pattern);
        }

        public void Send(string recipient, string message)
        {
            if (CheckEmail(recipient))
            {
                Console.WriteLine($"Email для {recipient}: {message}");
                
            }                
            else
            {
                throw new ArgumentException("Введенный email не соответствует формату");
            }
        }
    }
}
