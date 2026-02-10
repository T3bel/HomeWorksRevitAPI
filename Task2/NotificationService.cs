using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Task2
{
    public class NotificationService
    {
        private readonly ILogger _logger;
        private readonly INotificationSender _notificationSender;

        public NotificationService(ILogger logger, INotificationSender notificationSender)
        {
            _logger = logger;
            _notificationSender = notificationSender;
        }

        public void SendNotification(string message, string recipient)
        {
            
               string formattedMessage = $"Сообщение: {message}";

                _notificationSender.Send(recipient, formattedMessage);

                _logger.Info(recipient);
            
           


        }
    }

}
