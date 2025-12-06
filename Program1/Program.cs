

using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Security.Cryptography;
using System;

namespace Program1
{
    public class Program
    {
        
        /*
        public delegate void FirstDelegate(int number);
        public delegate void LogDelgate(string message);
        public delegate double MathDelegate(double number1, double number2);

        static void DoSomething(Action<string> callback)
        {
            callback.Invoke("I'm doing something...");
            Thread.Sleep(1500);
            callback.Invoke("I have finished doing something!");
        }*/

        static void Main(string[] args)
        {
            // 1
            /*
            Func<int, string> Parnost = delegate (int number)
            {
                if (number % 2 == 0)
                {
                    return "парне";
                }
                return "непарне";
            };

            Console.WriteLine($"1 — {Parnost(5)}");
            Console.WriteLine($"2 — {Parnost(8)}");
            Console.WriteLine($"0 — {Parnost(0)}");

            Console.WriteLine();*/
            // 2
            /*
            Func<double, double, double> Stepen = (x, y) => Math.Pow(x, y);

            Console.WriteLine($"2^2 = {Stepen(2, 2)}");
            Console.WriteLine($"3^3 = {Stepen(3, 3)}");
            Console.WriteLine($"10^0 = {Stepen(10, 0)}");
            
            Console.WriteLine();*/
            // 3
            /*
            Func<int, string> Weekend = delegate (int day)
            {
                if (day == 6 || day == 7)
                {
                    return "вихідний";
                }
                return "робочий";
            };

            for (int i = 1; i <= 7; i++)
            {
                Console.WriteLine($"День {i}: {Weekend(i)}");
            }

            Console.WriteLine(); */
            // 4
            /*
            Func<int[], (int min, int max, int minIndex, int maxIndex)> findMinMax = array =>
            {
                int min = array[0], max = array[0];
                int minIndex = 0, maxIndex = 0;

                for (int i = 1; i < array.Length; i++)
                {
                    if (array[i] < min)
                    {
                        min = array[i];
                        minIndex = i;
                    }
                    if (array[i] > max)
                    {
                        max = array[i];
                        maxIndex = i;
                    }
                }
                return (min, max, minIndex, maxIndex);
            };

            int[] testArray = { 3, 7, 2, 9, 1, 5, 8 };
            var result = findMinMax(testArray);
            Console.WriteLine($"Масив: [{string.Join(", ", testArray)}]");
            Console.WriteLine($"Мінімум: {result.min} (індекс {result.minIndex})");
            Console.WriteLine($"Максимум: {result.max} (індекс {result.maxIndex})");

            Console.WriteLine(); */
            // 5
            /*
            Func<int[], int[]> filter = array =>
            {
                int count = array.Count(x=> x % 2 != 0);
                int[] np = new int[count];
                int index = 0;
                foreach (int num in array)
                {
                    if (num % 2 != 0)
                    {
                        np[index++] = num;
                    }
                }
                return np;
            };

            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int[] numbers2 = filter(numbers);
            Console.WriteLine($"Оригінальний масив: [{string.Join(", ", numbers)}]");
            Console.WriteLine($"Непарні числа: [{string.Join(", ", numbers2)}]");
            Console.WriteLine(); */





            /*
            DoSomething((message) => File.WriteAllText("log3.txt", message));
            DoSomething(Console.WriteLine);

            // Action<double, double> mathActions = Add; Action - методи що не повертають значень

            Func<double, double, double> mathActions = Add;
            mathActions += Subtract;
            mathActions += Multiply;
            mathActions += Math.Pow;

            Predicate<int> checks = (num) => num % 2 == 0;
            checks += Int32.IsPow2;

            int[] numbers = { 10, 12, 12, -10, 0, 87 };

            int countOfPositive = numbers.Count((num) => num > 0);

            Console.WriteLine(countOfPositive);*/

            /*
            Alarm alarm = new Alarm("qwerty1234");
            Dog dog = new Dog();
            Mother mother = new Mother();

            Door door = new Door();

            door.DoorOpenEvent += alarm.OnDoorOpen;
            door.DoorOpenEvent += dog.OnDoorOpen;
            door.DoorOpenEvent += dog.OnDoorOpen;
            door.DoorOpenEvent += mother.OnDoorOpen;

            door.DoorOpenDelegate += alarm.OnDoorOpen;
            door.DoorOpenDelegate += dog.OnDoorOpen;
            door.DoorOpenDelegate += dog.OnDoorOpen;
            door.DoorOpenDelegate += mother.OnDoorOpen;
            */

            /*
            door.DoorOpenEvent.Invoke();
            door.DoorOpenEvent = null;
            door.DoorOpenDelegate = null;
            door.DoorOpenDelegate.Invoke();
            */

            /*
            door.OpenDoor();

            door.DoorOpenEvent -= alarm.OnDoorOpen;
            door.DoorOpenEvent -= dog.OnDoorOpen;
            door.DoorOpenEvent -= dog.OnDoorOpen;
            door.DoorOpenEvent -= mother.OnDoorOpen;
            door.DoorOpenEvent -= mother.OnDoorOpen;

            door.OpenDoor();
            */

            /*
            //LogDelgate ld = LogToConsole;
            //ld += LogToFile;

            //ld.Invoke($"Test message! {DateTime.Now:F}");

            //FirstDelegate fd = MethodForDelegate;

            //fd.Invoke(10);
            //fd(10);
            */

            /*
            MathDelegate math = delegate (double n1, double n2)
            {
                return n1 / n2;
            };

            math += (n1, n2) => n1 / n2; // лямбда-вираз

            math.Invoke(10, 3);


            DoSomething( (message) => File.WriteAllText("log2.txt", message) );

            DoSomething(LogToFile);
            */

            /*
            MathDelegate math = Add;
            math += Subtract;
            math += Multiply;

            Console.WriteLine(math.Invoke(10, 10));

            foreach(var method in math.GetInvocationList())
            {
                Console.WriteLine(method.DynamicInvoke(10, 10));
            }
            */
        }

        /*static double Add(double number1, double number2)
        {
            Console.WriteLine("Add");
            return number1 + number2;
        }

        static double Subtract(double number1, double number2)
        {
            Console.WriteLine("Subtract");
            return number1 - number2;
        }

        static double Multiply(double number1, double number2)
        {
            Console.WriteLine("Multiply");

            return (number1 * number2);
        }

        static void LogToConsole(string message)
        {
            Console.WriteLine(message);
        }

        static void LogToFile(string message)
        {
            File.WriteAllText("log.txt", message);
        }

        static void MethodForDelegate(int number)
        {
            Console.WriteLine(number);
        }*/
    }
}
