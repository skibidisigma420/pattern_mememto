using System;

namespace pattern_mememto.Interfaces
{
    // Интерфейс Снимка (IMemento) определяет минимальный набор методов
    // для получения метаданных снимка: имя, статус, сумму и дату создания.
    // Он не раскрывает внутреннее состояние Создателя напрямую.
    public interface IMemento
    {
        string GetName();    // Название снимка (например, дата + статус)
        string GetStatus();  // Статус заказа на момент снимка
        decimal GetTotal();  // Итоговая сумма заказа
        DateTime GetDate();  // Дата и время создания снимка
    }
}
