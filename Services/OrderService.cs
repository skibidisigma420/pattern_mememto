using System;
using pattern_mememto.Caretaker;
using pattern_mememto.Originator;

namespace pattern_mememto.Services
{
    // Класс OrderService управляет процессом работы с заказом.
    // Он использует Опекуна (Caretaker), чтобы сохранять состояние и откатывать при ошибках.
    public class OrderService
    {
        private readonly OrderCaretaker _caretaker;

        // При создании сервиса ему передают объект Создателя.
        public OrderService(OrderOriginator order)
        {
            _caretaker = new OrderCaretaker(order);
        }

        // Основной метод обработки заказа.
        public void ProcessOrder(OrderOriginator order)
        {
            try
            {
                // Перед любыми изменениями сохраняем текущее состояние.
                _caretaker.Backup();

                // Меняем статус — заказ в обработке.
                order.ChangeStatus("Processing");

                // Симуляция внешнего API или базы данных (может выбросить исключение).
                SimulateExternalApi(order);
                
                // Если всё прошло успешно, продолжаем.
                _caretaker.Backup();

                // Пример изменения суммы заказа.
                order.UpdateTotal(order.Save().GetTotal() + 100);

                // Снова сохраняем состояние перед следующими изменениями.
                _caretaker.Backup();

                // Меняем статус на "Отправлен".
                order.ChangeStatus("Shipped");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[OrderService] Error: {ex.Message}");
                _caretaker.Undo(); // При ошибке автоматически откатываем состояние.
            }
        }

        // Имитация работы с внешним API. Может случайно завершиться неудачей.
        private void SimulateExternalApi(OrderOriginator order)
        {
            Console.WriteLine("[OrderService] Sending order to external API...");
            if (new Random().Next(0, 3) == 0)
            {
                throw new Exception("External API failure!");
            }
            Console.WriteLine("[OrderService] API call succeeded!");
        }
    }
}
