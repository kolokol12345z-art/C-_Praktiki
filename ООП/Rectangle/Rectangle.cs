using System;

namespace Practice.OOP
{
    /// <summary>
    /// Описывает прямоугольник с координатами левого верхнего угла, шириной и высотой.
    /// </summary>
    public class Rectangle
    {
        private double _width;
        private double _height;

        /// <summary>
        /// Создает прямоугольник с указанными параметрами.
        /// </summary>
        /// <param name="x">Координата X левого верхнего угла.</param>
        /// <param name="y">Координата Y левого верхнего угла.</param>
        /// <param name="width">Ширина прямоугольника (не может быть отрицательной).</param>
        /// <param name="height">Высота прямоугольника (не может быть отрицательной).</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Возникает, если ширина или высота отрицательные.
        /// </exception>
        public Rectangle(double x, double y, double width, double height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        /// <summary>
        /// Координата X левого верхнего угла.
        /// </summary>
        public double X { get; set; }

        /// <summary>
        /// Координата Y левого верхнего угла.
        /// </summary>
        public double Y { get; set; }

        /// <summary>
        /// Ширина прямоугольника.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Возникает, если задано отрицательное значение.
        /// </exception>
        public double Width
        {
            get
            {
                return _width;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Ширина не может быть отрицательной.");
                }

                _width = value;
            }
        }

        /// <summary>
        /// Высота прямоугольника.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Возникает, если задано отрицательное значение.
        /// </exception>
        public double Height
        {
            get
            {
                return _height;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Высота не может быть отрицательной.");
                }

                _height = value;
            }
        }

        /// <summary>
        /// Периметр прямоугольника.
        /// </summary>
        public double Perimeter => 2 * (Width + Height);

        /// <summary>
        /// Площадь прямоугольника.
        /// </summary>
        public double Area => Width * Height;
    }

    /// <summary>
    /// Точка входа программы.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Демонстрирует использование класса Rectangle.
        /// </summary>
        /// <param name="args">Аргументы командной строки.</param>
        static void Main(string[] args)
        {
            var rectangle = new Rectangle(0, 0, 4, 3);

            Console.WriteLine($"Левый верхний угол: ({rectangle.X}, {rectangle.Y})");
            Console.WriteLine($"Ширина: {rectangle.Width}");
            Console.WriteLine($"Высота: {rectangle.Height}");
            Console.WriteLine($"Периметр: {rectangle.Perimeter}");
            Console.WriteLine($"Площадь: {rectangle.Area}");

            try
            {
                rectangle.Width = -5;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.ReadLine();
        }
    }
}
