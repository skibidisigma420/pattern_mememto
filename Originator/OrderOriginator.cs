using System;
using pattern_mememto.Interfaces;
using pattern_mememto.Mementos;

namespace pattern_mememto.Originator
{
    // Создатель (Originator) хранит состояние, которое может изменяться во времени.
    // Он может создавать снимки (Save) и восстанавливать своё состояние из них (Restore).
    public class OrderOriginator
    {
        private string _status;  // Текущее состояние заказа
        private decimal _total;  // Текущая сумма заказа

        // Инициализация Создателя — новый заказ создаётся с состоянием "Created".
        public OrderOriginator(decimal total)
        {
            _total = total;
            _status = "Created";
            Console.WriteLine($"OrderOriginator: Initial status {_status}, total {_total}");
        }

        // Изменение статуса заказа (например, Created → Processing → Shipped).
        public void ChangeStatus(string newStatus)
        {
            Console.WriteLine($"OrderOriginator: Changing status from {_status} to {newStatus}");
            _status = newStatus;
        }

        // Обновление итоговой суммы заказа.
        public void UpdateTotal(decimal newTotal)
        {
            Console.WriteLine($"OrderOriginator: Updating total from {_total} to {newTotal}");
            _total = newTotal;
        }

        // Сохраняет текущее состояние внутри нового объекта-снимка.
        public IMemento Save()
        {
            return new OrderMemento(_status, _total);
        }

        // Восстанавливает состояние Создателя из переданного снимка.
        public void Restore(IMemento memento)
        {
            if (memento is not OrderMemento concrete)
                throw new Exception("Unknown memento type");

            _status = concrete.GetStatus();
            _total = concrete.GetTotal();
            Console.WriteLine($"OrderOriginator: State restored to Status={_status}, Total={_total}");
        }
    }
}
