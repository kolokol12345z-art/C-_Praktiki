using System;
using System.Collections;
using System.Collections.Generic;

namespace Practice.Collections
{
    /// <summary>
    /// Стек на базе массива с удвоением ёмкости и доступом по глубине.
    /// </summary>
    /// <typeparam name="T">Тип элементов стека.</typeparam>
    public class SmartStack<T> : IEnumerable<T>
    {
        private const int DefaultCapacity = 4;

        private T[] _items;
        private int _count;

        /// <summary>
        /// Создает пустой стек с ёмкостью по умолчанию (4 элемента).
        /// </summary>
        public SmartStack()
            : this(DefaultCapacity)
        {
        }

        /// <summary>
        /// Создает пустой стек с указанной ёмкостью.
        /// </summary>
        /// <param name="capacity">Начальная ёмкость стека.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Возникает, если ёмкость отрицательная.
        /// </exception>
        public SmartStack(int capacity)
        {
            if (capacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity));
            }

            _items = new T[capacity];
        }

        /// <summary>
        /// Создает стек и копирует в него элементы коллекции.
        /// Последний элемент коллекции становится вершиной стека.
        /// </summary>
        /// <param name="collection">Коллекция с исходными элементами.</param>
        /// <exception cref="ArgumentNullException">
        /// Возникает, если коллекция равна null.
        /// </exception>
        public SmartStack(IEnumerable<T> collection)
        {
            if (collection == null)
            {
                throw new ArgumentNullException(nameof(collection));
            }

            _items = new T[GetCount(collection)];

            foreach (var item in collection)
            {
                Push(item);
            }
        }

        /// <summary>
        /// Количество элементов в стеке.
        /// </summary>
        public int Count => _count;

        /// <summary>
        /// Ёмкость стека (длина внутреннего массива).
        /// </summary>
        public int Capacity => _items.Length;

        /// <summary>
        /// Возвращает или задает элемент по глубине: 0 - вершина, Count - 1 - основание.
        /// </summary>
        /// <param name="depth">Глубина элемента.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Возникает, если глубина выходит за границы стека.
        /// </exception>
        public T this[int depth]
        {
            get
            {
                CheckDepth(depth);

                return _items[_count - 1 - depth];
            }
            set
            {
                CheckDepth(depth);

                _items[_count - 1 - depth] = value;
            }
        }

        /// <summary>
        /// Добавляет элемент на вершину стека.
        /// </summary>
        /// <param name="item">Добавляемый элемент.</param>
        public void Push(T item)
        {
            EnsureCapacity(_count + 1);

            _items[_count] = item;
            _count++;
        }

        /// <summary>
        /// Добавляет на вершину стека элементы коллекции.
        /// Последний элемент коллекции становится вершиной стека.
        /// </summary>
        /// <param name="collection">Коллекция добавляемых элементов.</param>
        /// <exception cref="ArgumentNullException">
        /// Возникает, если коллекция равна null.
        /// </exception>
        public void PushRange(IEnumerable<T> collection)
        {
            if (collection == null)
            {
                throw new ArgumentNullException(nameof(collection));
            }

            EnsureCapacity(_count + GetCount(collection));

            foreach (var item in collection)
            {
                Push(item);
            }
        }

        /// <summary>
        /// Удаляет элемент с вершины стека и возвращает его.
        /// </summary>
        /// <returns>Элемент с вершины стека.</returns>
        /// <exception cref="InvalidOperationException">
        /// Возникает, если стек пуст.
        /// </exception>
        public T Pop()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Стек пуст.");
            }

            _count--;

            var item = _items[_count];
            _items[_count] = default!;

            return item;
        }

        /// <summary>
        /// Возвращает элемент с вершины стека без удаления.
        /// </summary>
        /// <returns>Элемент с вершины стека.</returns>
        /// <exception cref="InvalidOperationException">
        /// Возникает, если стек пуст.
        /// </exception>
        public T Peek()
        {
            if (_count == 0)
            {
                throw new InvalidOperationException("Стек пуст.");
            }

            return _items[_count - 1];
        }

        /// <summary>
        /// Проверяет, есть ли элемент в стеке.
        /// </summary>
        /// <param name="item">Искомый элемент.</param>
        /// <returns>true, если элемент найден, иначе false.</returns>
        public bool Contains(T item)
        {
            var comparer = EqualityComparer<T>.Default;

            for (var i = 0; i < _count; i++)
            {
                if (comparer.Equals(_items[i], item))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Возвращает перечислитель, обходящий стек от вершины к основанию.
        /// </summary>
        /// <returns>Перечислитель элементов стека.</returns>
        public IEnumerator<T> GetEnumerator()
        {
            for (var i = _count - 1; i >= 0; i--)
            {
                yield return _items[i];
            }
        }

        /// <summary>
        /// Возвращает необобщенный перечислитель элементов стека.
        /// </summary>
        /// <returns>Перечислитель элементов стека.</returns>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        /// <summary>
        /// Увеличивает ёмкость в два раза, пока она не станет достаточной.
        /// </summary>
        /// <param name="required">Требуемое количество элементов.</param>
        private void EnsureCapacity(int required)
        {
            if (required <= _items.Length)
            {
                return;
            }

            var newCapacity = _items.Length == 0 ? DefaultCapacity : _items.Length * 2;

            while (newCapacity < required)
            {
                newCapacity *= 2;
            }

            Array.Resize(ref _items, newCapacity);
        }

        /// <summary>
        /// Проверяет, что глубина находится в границах стека.
        /// </summary>
        /// <param name="depth">Проверяемая глубина.</param>
        private void CheckDepth(int depth)
        {
            if (depth < 0 || depth >= _count)
            {
                throw new ArgumentOutOfRangeException(nameof(depth));
            }
        }

        /// <summary>
        /// Определяет количество элементов в коллекции.
        /// </summary>
        /// <param name="collection">Коллекция.</param>
        /// <returns>Количество элементов.</returns>
        private static int GetCount(IEnumerable<T> collection)
        {
            if (collection is ICollection<T> sized)
            {
                return sized.Count;
            }

            var count = 0;

            foreach (var item in collection)
            {
                count++;
            }

            return count;
        }
    }

    /// <summary>
    /// Точка входа программы.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Демонстрирует работу класса SmartStack.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            var stack = new SmartStack<int>();

            for (var i = 1; i <= 5; i++)
            {
                stack.Push(i);
            }

            Console.WriteLine($"Количество: {stack.Count}, ёмкость: {stack.Capacity}");

            stack.PushRange(new[] { 10, 20 });
            Console.WriteLine($"Вершина: {stack.Peek()}");
            Console.WriteLine($"Извлечено: {stack.Pop()}");

            Console.WriteLine($"Содержит 3: {stack.Contains(3)}");
            Console.WriteLine($"Содержит 100: {stack.Contains(100)}");
            Console.WriteLine($"Элемент на глубине 0: {stack[0]}");
            Console.WriteLine($"Элемент на глубине {stack.Count - 1}: {stack[stack.Count - 1]}");

            Console.WriteLine("Обход от вершины к основанию:");

            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }

            try
            {
                new SmartStack<int>().Pop();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.ReadLine();
        }
    }
}
