namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // завдання 1
            Console.WriteLine("\"It's easy to win forgiveness for being wrong;" +
                "\n\t being right is what gets you into real trouble\".\r\n Bjarne Stroustrup");
            Console.WriteLine("-----------------");
            //--------------------------------------------------------------
            //завдання 2
            Console.WriteLine("Введіть п'ять чисел (через Enter):");
            int num1 = Convert.ToInt32(Console.ReadLine());
            int num2 = Convert.ToInt32(Console.ReadLine());
            int num3 = Convert.ToInt32(Console.ReadLine());
            int num4 = Convert.ToInt32(Console.ReadLine());
            int num5 = Convert.ToInt32(Console.ReadLine());

            int sum = num1 + num2 + num3 + num4 + num5;
            int mult = num1 * num2 * num3 * num4 * num5;

            int min = num1;
            if (num2 < min) min = num2;
            if (num3 < min) min = num3;
            if (num4 < min) min = num4;
            if (num5 < min) min = num5;

            int max = num1;
            if (num2 > max) max = num2;
            if (num3 > max) max = num3;
            if (num4 > max) max = num4;
            if (num5 > max) max = num5;

            //result
            Console.WriteLine();
            Console.WriteLine("Сума: " + sum);
            Console.WriteLine("Добуток: " + mult);
            Console.WriteLine("MAX: " + max);
            Console.WriteLine("Min: " + min);            
            Console.Write("-------------------\n");
            //-------------------------------------

            //Завдання 3
            Console.Write("Введіть шестизначне число: ");
            string numbers = Console.ReadLine();
            Console.Write("Result:");
            Console.Write(numbers[5]);
            Console.Write(numbers[4]);
            Console.Write(numbers[3]);
            Console.Write(numbers[2]);
            Console.Write(numbers[1]);
            Console.Write(numbers[0]);

            Console.Write("\n---------------------------");
            Console.WriteLine();
            //-----------------

            //Завдання 4
            Console.Write("Введіть початок діапазону: ");
            int start = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введіть кінець діапазону: ");
            int end = Convert.ToInt32(Console.ReadLine());

            int f1 = 0;
            int f2 = 1;

            Console.Write("Числа Фібоначчі в діапазоні: ");
            while (f1<=end)
            {
                if (f1 > start)
                {
                    Console.Write(f1 + " ");
                }
                int next = f1+f2;
                f1 = f2;
                f2 = next;
            }
            Console.WriteLine();
            //-------------------------------------

            //Завдання 5
            Console.Write("---------------------------\n");
            int A = 3;
            int B = 7;

            for(int i = A;i<=B;i++)
            {
                for(int j = 0;j<i;j++)
                {
                    Console.Write(i+ " ");
                }
                Console.WriteLine();
            }
            Console.Write("-------------------\n");
            //---------------------------

            // Завдання 6
            Console.Write("Вводимо довжину лінії: ");
            int length = Convert.ToInt32(Console.ReadLine());

            Console.Write("Вводимо символ: ");
            char symbol = Convert.ToChar(Console.ReadLine());

            Console.Write("ВВодимо направлення (г - горизонтальне; в - вертикальне): ");
            string direction = Console.ReadLine().ToLower();
            
            if (length<=0)
            {
                Console.Write("ERROR"); 
                return;
            }
            if(direction != "г" && direction != "горизонтальна" && direction != "в" && direction != "вертикальна") { 
                Console.Write("ERROR");
                return;
            }
            Console.WriteLine("\n--- Результат ---");
            if (direction == "г" || direction == "горизонтальна")
            {
                for (int i = 0; i < length; i++)
                {
                    Console.Write(symbol);
                }
                Console.WriteLine();
            }
            if (direction == "в" || direction == "вертикальна")
            {
                for (int i = 0; i < length; i++)
                {
                    Console.WriteLine(symbol);
                }
                Console.WriteLine();
            }
            Console.Write("---------------------------\n");
            //-----------------

            //Завдання 7
            Console.Write("ВВодимо число N: ");
            int number = Convert.ToInt32(Console.ReadLine());
            if (number < 1)
            {
                Console.WriteLine("ERROR");
                return;
            }
            Console.WriteLine("\n Паліндром від 1 до " + number + ":");
            for (int i = 1; i <= number; i++)
            {
                int startnum = i;
                int temp = i;
                int reversednum = 0;

                // разворот
                while (temp > 0)
                {
                    int endnum = temp % 10;                          
                    reversednum = (reversednum * 10) + endnum;      
                    temp = temp / 10;
                }
                if(startnum == reversednum)
                {
                    Console.Write(startnum + " ");
                }
            }
            Console.WriteLine("\n--------------\n");
            //--------------------

            //завдання 8
            Console.Write("Вводимо висоту піраміди: ");
            int num = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("\n--- Результат ---");
            for(int i = 1;i<= num;i++)
            {
                for(int j = 1;j<= i;j++)
                {
                    Console.Write(j + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}
