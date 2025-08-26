namespace _20250826_IfWhileDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("k? : ");
            string s = Console.ReadLine();

            int k;

            if (int.TryParse(s, out k))
            {
                Console.WriteLine("Parse Ok!");
            }
            else
            {
                Console.WriteLine(":(");
                k = 12;
            }
            

            // if (<codition>)
            if (k > 0)
            {    // <codition>: true
                k += 2;
            }


            Console.WriteLine("k = {0}", k);

            // :(
            int player1Dir = 2;

            switch (player1Dir)
            {
                case 1:   // Up
                    Console.WriteLine("-^-");
                    break;
                case 2:    // Down
                    Console.WriteLine("-v-");
                    break;
                case 3:
                    Console.WriteLine("<--");
                    break;
                case 4:
                    Console.WriteLine("-->");
                    break;
                case 0:
                default:
                    Console.WriteLine("---");            
                    break;
            }

            Direction player1 = Direction.Down;

            switch (player1)
            {
                case Direction.No:
                    Console.WriteLine("---");
                    break;
                case Direction.Up:
                    Console.WriteLine("-^-");
                    break;
                case Direction.Down:
                    Console.WriteLine("-v-");
                    break;
                case Direction.Left:
                    Console.WriteLine("<--");
                    break;
                case Direction.Right:
                    Console.WriteLine("-->");
                    break;
                default:
                    break;
            }

            int a = 256;

            int b = 384;

            // цикл з передумовою
            while (a != b)
            {
                if (a > b)
                {
                    a -= b;
                }
                else
                {
                    b -= a;
                }
            }

            Console.WriteLine($"a = b = {a}");

            // цикл з післяумовою
            // do < expr2 > while (< exp1 >);
            //do
            //{
            // <body>;
            //} while (<condition>);

                          // n! = n * (n-1)!
                          // 0! = 1
            int n = 5;    // 5 * 4 * 3 * 2 * 1

            int factorial = 1;

            do
            {
                factorial *= n;
                //n -= 1;
                --n;
                //n--;
            } while (n > 0);

            Console.WriteLine($"5! = {factorial}");


            //for (<expr1>; <expr2>; <expr3>)
            //{
            //    <body>;
            //}

            n = 5;

            int factorial2 = 1;
            for (int i = 1; i <= n; i++)
            {
                factorial2 *= i;
            }

            Console.WriteLine($"{n}! = {factorial2}");

            int factorial3 = 1;
            for (int i = n; i > 1; i--)
            {
                factorial3 *= i;
            }

            Console.WriteLine($"{n}! = {factorial3}");

            #region ---===   Arrays   ===---

            int[] source = new int[n];

            Random rnd = new Random();

            for (int i = 0; i < source.Length; i++)
            {
                source[i] = rnd.Next(-100, 101);
            }

            Console.WriteLine("source:");
            for (int i = 0; i < source.Length; i++)
            {
                Console.Write($"{source[i]} "); 
            }
            Console.WriteLine();

            Array.Resize(ref source, source.Length + 3);

            Console.WriteLine("source:");
            for (int i = 0; i < source.Length; i++)
            {
                Console.Write($"{source[i]} ");
            }
            Console.WriteLine();

            Array.Sort(source);

            Console.WriteLine("source:");
            for (int i = 0; i < source.Length; i++)
            {
                Console.Write($"{source[i]} ");
            }
            Console.WriteLine();

            Array.Reverse(source);

            Console.WriteLine("source:");
            for (int i = 0; i < source.Length; i++)
            {
                Console.Write($"{source[i]} ");
            }
            Console.WriteLine();

            // break - закінчення роботи циклу

            Console.WriteLine("source (positive numbers):");
            for (int i = 0; i < source.Length; i++)
            {
                if (source[i] <= 0)
                {
                    break;
                }

                Console.Write($"{source[i]} ");
            }
            Console.WriteLine();

            // continue - Закінчення роботи поточної ітерації і початок нової
            Console.WriteLine("source (negative numbers):");
            for (int i = 0; i < source.Length; i++)
            {
                if (source[i] >= 0)
                {
                    continue;
                }

                Console.Write($"{source[i]} ");
            }
            Console.WriteLine();

            #endregion



        }
    }
}
