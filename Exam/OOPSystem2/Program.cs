namespace OOPSystem2
{
    public class Program
    {
        public static List<int> numbers = new List<int> { 10, 20, 30, 40, 50, 60 };

        public delegate int MathOperation(int a, int b);
        static void Main(string[] args)
        {
            // Filter numbers greater than 30
            List<int> greaterThan30 = Filter(n => n > 30);
            Console.WriteLine("Numbers greater than 30:");
            foreach (int number in greaterThan30)
            {
                Console.WriteLine(number);
            }


            // Filter even numbers
            Func<int, bool> isEven = n => n % 2 == 0;
            Console.WriteLine("\nCheck if numbers are even:");
            foreach (int number in numbers)
            {
                Console.WriteLine($"{number} -> {isEven(number)}");
            }


            // Print numbers
            Action<int> print = n => Console.Write(n + " ");

            Console.WriteLine("\nPrint all numbers:");
            foreach (int number in numbers)
            {
                print(number);
            }
            Console.WriteLine();


            // Custom delegate MathOperation for addition and multiplication.
            MathOperation add = (a, b) => a + b;
            MathOperation multiply = (a, b) => a * b;
            int x = 5, y = 10;
            Console.WriteLine($"\nAddition: {x} + {y} = {add(x, y)}");
            Console.WriteLine($"Multiplication: {x} * {y} = {multiply(x, y)}");
        }


        public static List<int> Filter(Predicate<int> pred)
        {
            List<int> filteredNumbers = new List<int>();
            foreach (int number in numbers)
            {
                if (pred(number))
                {
                    filteredNumbers.Add(number);
                }
            }
            return filteredNumbers;
        }
    }
}
