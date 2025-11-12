using System;
using pattern_mememto.Caretaker;
using pattern_mememto.Services;
using pattern_mememto.Originator;

namespace pattern_mememto
{
    // Точка входа программы (Client).
    // Создаёт объект Создателя и Сервиса, запускает обработку заказа.
    class Program
    {
        static void Main()
        {
            // Создаём новый заказ с суммой 499.99.
            OrderOriginator order = new OrderOriginator(499.99m);

            // Создаём сервис, управляющий процессом обработки и отката.
            OrderService service = new OrderService(order);

            // Запускаем процесс обработки заказа.
            service.ProcessOrder(order);

            Console.WriteLine("\nFinal order state displayed in console.");
        }
    }
}
