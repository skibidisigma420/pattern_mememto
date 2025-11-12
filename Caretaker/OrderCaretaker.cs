using System;
using System.Collections.Generic;
using System.Linq;
using pattern_mememto.Interfaces;
using pattern_mememto.Originator;

namespace pattern_mememto.Caretaker
{
    // Опекун (Caretaker) хранит историю снимков (mementos) и управляет
    // процессом сохранения и восстановления состояния Создателя (Originator).
    // Он не имеет прямого доступа к внутренним данным снимков, работает
    // только через интерфейс IMemento.
    public class OrderCaretaker
    {
        // Список для хранения последовательности снимков состояний.
        private readonly List<IMemento> _mementos = new List<IMemento>();

        // Ссылка на Создателя, состояние которого будет сохраняться и восстанавливаться.
        private readonly OrderOriginator _originator;

        // При создании Опекуна ему передают конкретного Создателя.
        public OrderCaretaker(OrderOriginator originator)
        {
            _originator = originator;
        }

        // Создаёт снимок текущего состояния Создателя и сохраняет его в историю.
        public void Backup()
        {
            Console.WriteLine("\nOrderCaretaker: Saving state...");
            _mementos.Add(_originator.Save());
        }

        // Восстанавливает последнее сохранённое состояние.
        public void Undo()
        {
            if (_mementos.Count == 0) return;

            var memento = _mementos.Last();
            _mementos.Remove(memento);

            Console.WriteLine("OrderCaretaker: Restoring state to: " + memento.GetName());
            _originator.Restore(memento);
        }

        // Отображает список всех сохранённых снимков (историю изменений).
        public void ShowHistory()
        {
            Console.WriteLine("OrderCaretaker: Memento history:");
            foreach (var memento in _mementos)
            {
                Console.WriteLine(memento.GetName());
            }
        }
    }
}
