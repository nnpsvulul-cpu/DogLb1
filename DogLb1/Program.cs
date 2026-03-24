using System;

namespace Dog_Project
{
    // Класс Собака
    class Dog
    {
        // Атрибуты класса
        public string Кличка;   // кличка - string
        public string Порода;   // порода - string
        public float Возраст;   // возраст - float

        // Конструктор без параметров
        public Dog()
        {
            Кличка = "Неизвестно";
            Порода = "Неизвестно";
            Возраст = 0;
        }

        // Конструктор с параметрами
        public Dog(string кличка, string порода, float возраст)
        {
            Кличка = кличка;
            Порода = порода;
            Возраст = возраст;
        }

        // Метод для вывода информации о собаке
        public void ВывестиИнфо()
        {
            Console.WriteLine($"Кличка: {Кличка}");
            Console.WriteLine($"Порода: {Порода}");
            Console.WriteLine($"Возраст: {Возраст} лет");
            Console.WriteLine("-------------------");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Создание объекта через конструктор без параметров
            Dog dog1 = new Dog();
            Console.WriteLine("Собака 1 (конструктор без параметров):");
            dog1.ВывестиИнфо();

            // Создание объекта через конструктор с параметрами
            Dog dog2 = new Dog("Барсик", "Лабрадор", 3.5f);
            Console.WriteLine("Собака 2 (конструктор с параметрами):");
            dog2.ВывестиИнфо();

            Dog dog3 = new Dog("Рекс", "Немецкая овчарка", 5f);
            Console.WriteLine("Собака 3 (конструктор с параметрами):");
            dog3.ВывестиИнфо();

            Console.ReadKey();
        }
    }
}