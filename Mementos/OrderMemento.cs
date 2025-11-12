using System;
using pattern_mememto.Interfaces;

namespace pattern_mememto.Mementos
{
    // Конкретный Снимок (Memento).
    // Хранит внутреннее состояние Создателя (OrderOriginator) в определённый момент.
    // Снимок неизменяем (иммутабелен) — все поля readonly и задаются только в конструкторе.
    public class OrderMemento : IMemento
    {
        private readonly string _status;   // Состояние заказа (Created, Processing, Shipped и т.д.)
        private readonly decimal _total;   // Итоговая сумма заказа на момент сохранения
        private readonly DateTime _date;   // Метка времени, когда снимок был создан

        // При создании снимка состояние сохраняется один раз и больше не меняется.
        public OrderMemento(string status, decimal total)
        {
            _status = status;
            _total = total;
            _date = DateTime.Now;
        }

        // Методы доступа, используемые Создателем при восстановлении.
        public string GetStatus() => _status;
        public decimal GetTotal() => _total;
        public DateTime GetDate() => _date;

        // Метод, используемый Опекуном для отображения информации о снимке.
        public string GetName() => $"{_date} / Status={_status}, Total={_total}";
    }
}
