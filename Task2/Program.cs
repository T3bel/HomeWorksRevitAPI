using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;


namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Запрашиваем у пользователя тип уведомления
                Console.WriteLine("Выберите тип уведомления:");
                Console.WriteLine("Email");
                Console.WriteLine("SMS");

                Console.Write("Ваш выбор: ");

                var choice = Console.ReadLine().ToLower();
                if (string.IsNullOrEmpty(choice) || (choice != "email" && choice != "sms"))                
                    throw new ArgumentException("Неверный выбор. Введите Email или SMS");
                


                var serviceProvider = Services.ConfigureServices(choice);

                // Получаем сервис из контейнера
                var notificationService = serviceProvider.GetRequiredService<NotificationService>();

                // Данные для отправки
                Console.Write("\nВведите сообщение: ");
                string message = Console.ReadLine();

                Console.Write("Введите получателя: ");
                string recipient = Console.ReadLine();


                // Отправляем уведомление
                notificationService.SendNotification(message, recipient);

                Console.WriteLine("\n Уведомление отправлено успешно!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка ввода: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }


            Console.WriteLine("\n Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }


}
