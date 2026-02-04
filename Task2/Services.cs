using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace Task2
{
    public static class Services
    {
        public static ServiceProvider ConfigureServices(string typeOfNotify)
        {
            var services = new ServiceCollection();

            services.AddSingleton<ILogger, Logger>();

            switch (typeOfNotify.ToLower())
            {
                case "email":
                    services.AddSingleton<INotificationSender, EmailSender>();
                    break;
                case "sms":
                    services.AddSingleton<INotificationSender, SmsSender>();
                    break;
                default:
                    throw new ArgumentException("Неизвестный тип уведомления");
            }

            services.AddSingleton<NotificationService>();

            return services.BuildServiceProvider();
        }
    }
}

