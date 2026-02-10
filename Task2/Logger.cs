using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO; 

namespace Task2
{
    internal class Logger : ILogger
    {
        public void Info(string recipient)
        {
            File.WriteAllText("log.txt", $"Отправлено уведомление для {recipient}");
        }
    }
}
