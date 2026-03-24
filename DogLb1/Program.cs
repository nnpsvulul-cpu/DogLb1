namespace DogLb1
{
    class Dog
    {
        public string Кличка;
        public string Порода;
        public float Возраст;

        public Dog()
        {
            Кличка = "Неизвестно";
            Порода = "Неизвестно";
            Возраст = 0;
        }

        public Dog(string кличка, string порода, float возраст)
        {
            Кличка = кличка;
            Порода = порода;
            Возраст = возраст;
        }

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
            // Объект через конструктор без параметров
            Dog dog1 = new Dog();
            Console.WriteLine("Собака 1:");
            dog1.ВывестиИнфо();

            // Объекты через конструктор с параметрами
            Dog dog2 = new Dog("Барсик", "Лабрадор", 3.5f);
            Console.WriteLine("Собака 2:");
            dog2.ВывестиИнфо();

            Dog dog3 = new Dog("Рекс", "Немецкая овчарка", 5f);
            Console.WriteLine("Собака 3:");
            dog3.ВывестиИнфо();

            Console.ReadKey();
        }
    }

}