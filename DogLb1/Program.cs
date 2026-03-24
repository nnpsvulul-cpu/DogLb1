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
        }
    }
}