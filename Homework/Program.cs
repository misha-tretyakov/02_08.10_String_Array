namespace Homework
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            //task 1
            int[] A = new int[5];
            double[,] B = new double[3, 4];
            Random random1 = new Random();

            for (int i = 0; i < A.Length; i++)
            {
                Console.Write("Enter A[" + (i + 1) + "]: ");
                A[i] = int.Parse(Console.ReadLine());
            }

            double max1 = A[0];
            double min1 = A[0];
            double sum1 = 0;
            double product1 = 1;
            long evenSum1 = 0;
            double oddColumnsSum1 = 0;

            Console.Write("A: ");

            for (int i = 0; i < A.Length; i++)
            {
                Console.Write(A[i] + " ");

                if (A[i] > max1)
                {
                    max1 = A[i];
                }

                if (A[i] < min1)
                {
                    min1 = A[i];
                }

                sum1 += A[i];
                product1 *= A[i];

                if (A[i] % 2 == 0)
                {
                    evenSum1 += A[i];
                }
            }

            Console.WriteLine();
            Console.WriteLine("B:");

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    B[i, j] = random1.Next(-100, 101) / 10.0;
                    Console.Write(B[i, j] + " ");

                    if (B[i, j] > max1)
                    {
                        max1 = B[i, j];
                    }

                    if (B[i, j] < min1)
                    {
                        min1 = B[i, j];
                    }

                    sum1 += B[i, j];
                    product1 *= B[i, j];

                    if (j % 2 == 0)
                    {
                        oddColumnsSum1 += B[i, j];
                    }
                }

                Console.WriteLine();
            }

            Console.WriteLine("Maximum: " + max1);
            Console.WriteLine("Minimum: " + min1);
            Console.WriteLine("Sum: " + sum1);
            Console.WriteLine("Product: " + product1);
            Console.WriteLine("Sum of even A elements: " + evenSum1);
            Console.WriteLine("Sum of B columns 1 and 3: " + oddColumnsSum1);

            //task 2
            int[,] matrix2 = new int[5, 5];
            Random random2 = new Random();

            Console.WriteLine("Matrix 5x5:");

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    matrix2[i, j] = random2.Next(-100, 101);
                    Console.Write(matrix2[i, j] + " ");
                }

                Console.WriteLine();
            }

            int min2 = matrix2[0, 0];
            int max2 = matrix2[0, 0];
            int minPosition2 = 0;
            int maxPosition2 = 0;

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (matrix2[i, j] < min2)
                    {
                        min2 = matrix2[i, j];
                        minPosition2 = i * 5 + j;
                    }

                    if (matrix2[i, j] > max2)
                    {
                        max2 = matrix2[i, j];
                        maxPosition2 = i * 5 + j;
                    }
                }
            }

            int start2 = minPosition2;
            int end2 = maxPosition2;

            if (start2 > end2)
            {
                int temp2 = start2;
                start2 = end2;
                end2 = temp2;
            }

            int sum2 = 0;

            for (int i = start2 + 1; i < end2; i++)
            {
                sum2 += matrix2[i / 5, i % 5];
            }

            Console.WriteLine("Minimum: " + min2);
            Console.WriteLine("Maximum: " + max2);
            Console.WriteLine("Sum between minimum and maximum: " + sum2);

            //task 3
            Console.Write("Enter text (English or Ukrainian): ");
            string text3 = Console.ReadLine();

            Console.Write("Enter shift: ");
            int shift3 = int.Parse(Console.ReadLine());

            Console.Write("1 - Encrypt, 2 - Decrypt: ");
            int mode3 = int.Parse(Console.ReadLine());

            string[] alphabets3 =
            {
                "ABCDEFGHIJKLMNOPQRSTUVWXYZ",
                "abcdefghijklmnopqrstuvwxyz",
                "АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ",
                "абвгґдеєжзиіїйклмнопрстуфхцчшщьюя"
            };

            if (mode3 == 1 || mode3 == 2)
            {
                string result3 = "";

                for (int i = 0; i < text3.Length; i++)
                {
                    char symbol3 = text3[i];
                    bool found3 = false;

                    for (int a = 0; a < alphabets3.Length && !found3; a++)
                    {
                        for (int j = 0; j < alphabets3[a].Length; j++)
                        {
                            if (text3[i] == alphabets3[a][j])
                            {
                                int offset3 = shift3 % alphabets3[a].Length;

                                if (mode3 == 2)
                                {
                                    offset3 = -offset3;
                                }

                                int index3 = (j + offset3 + alphabets3[a].Length)
                                             % alphabets3[a].Length;

                                symbol3 = alphabets3[a][index3];
                                found3 = true;
                                break;
                            }
                        }
                    }

                    result3 += symbol3;
                }

                Console.WriteLine("Result: " + result3);
            }
            else
            {
                Console.WriteLine("Invalid choice");
            }

            //task 4
            Console.Write("1 - Multiply by a number, 2 - Add matrices, 3 - Multiply matrices: ");
            int operation4 = int.Parse(Console.ReadLine());

            Console.Write("Enter rows of the first matrix: ");
            int rows4 = int.Parse(Console.ReadLine());

            Console.Write("Enter columns of the first matrix: ");
            int columns4 = int.Parse(Console.ReadLine());

            int secondColumns4 = columns4;

            if (operation4 == 3)
            {
                Console.Write("Enter columns of the second matrix: ");
                secondColumns4 = int.Parse(Console.ReadLine());
            }

            if (operation4 < 1 || operation4 > 3 ||
                rows4 <= 0 || columns4 <= 0 || secondColumns4 <= 0)
            {
                Console.WriteLine("Invalid choice or matrix size");
            }
            else
            {
                double[,] firstMatrix4 = new double[rows4, columns4];

                for (int i = 0; i < rows4; i++)
                {
                    for (int j = 0; j < columns4; j++)
                    {
                        Console.Write("First matrix [" + (i + 1) + "," + (j + 1) + "]: ");
                        firstMatrix4[i, j] = double.Parse(Console.ReadLine());
                    }
                }

                double[,] result4 = new double[rows4, secondColumns4];

                if (operation4 == 1)
                {
                    Console.Write("Enter multiplier: ");
                    double multiplier4 = double.Parse(Console.ReadLine());

                    for (int i = 0; i < rows4; i++)
                    {
                        for (int j = 0; j < columns4; j++)
                        {
                            result4[i, j] = firstMatrix4[i, j] * multiplier4;
                        }
                    }
                }
                else
                {
                    int secondRows4 = rows4;

                    if (operation4 == 3)
                    {
                        secondRows4 = columns4;
                    }

                    double[,] secondMatrix4 = new double[secondRows4, secondColumns4];

                    for (int i = 0; i < secondRows4; i++)
                    {
                        for (int j = 0; j < secondColumns4; j++)
                        {
                            Console.Write("Second matrix [" + (i + 1) + "," + (j + 1) + "]: ");
                            secondMatrix4[i, j] = double.Parse(Console.ReadLine());
                        }
                    }

                    if (operation4 == 2)
                    {
                        for (int i = 0; i < rows4; i++)
                        {
                            for (int j = 0; j < columns4; j++)
                            {
                                result4[i, j] = firstMatrix4[i, j] + secondMatrix4[i, j];
                            }
                        }
                    }
                    else
                    {
                        for (int i = 0; i < rows4; i++)
                        {
                            for (int j = 0; j < secondColumns4; j++)
                            {
                                for (int k = 0; k < columns4; k++)
                                {
                                    result4[i, j] += firstMatrix4[i, k] * secondMatrix4[k, j];
                                }
                            }
                        }
                    }
                }

                Console.WriteLine("Result matrix:");

                for (int i = 0; i < rows4; i++)
                {
                    for (int j = 0; j < secondColumns4; j++)
                    {
                        Console.Write(result4[i, j] + " ");
                    }

                    Console.WriteLine();
                }
            }

            //task 5
            Console.Write("Enter an expression with + and -: ");
            string expression5 = Console.ReadLine();

            double result5 = 0;
            int position5 = 0;
            int operationSign5 = 1;
            bool valid5 = true;
            bool hasNumber5 = false;

            while (position5 < expression5.Length)
            {
                while (position5 < expression5.Length &&
                       (expression5[position5] == ' ' || expression5[position5] == '\t'))
                {
                    position5++;
                }

                int numberSign5 = 1;

                while (position5 < expression5.Length &&
                       (expression5[position5] == '+' || expression5[position5] == '-'))
                {
                    if (expression5[position5] == '-')
                    {
                        numberSign5 = -numberSign5;
                    }

                    position5++;

                    while (position5 < expression5.Length &&
                           (expression5[position5] == ' ' || expression5[position5] == '\t'))
                    {
                        position5++;
                    }
                }

                double number5 = 0;
                double fraction5 = 0.1;
                bool separator5 = false;
                bool hasDigit5 = false;

                while (position5 < expression5.Length)
                {
                    char symbol5 = expression5[position5];

                    if (symbol5 >= '0' && symbol5 <= '9')
                    {
                        int digit5 = symbol5 - '0';

                        if (separator5)
                        {
                            number5 += digit5 * fraction5;
                            fraction5 /= 10;
                        }
                        else
                        {
                            number5 = number5 * 10 + digit5;
                        }

                        hasDigit5 = true;
                        position5++;
                    }
                    else if ((symbol5 == '.' || symbol5 == ',') && !separator5)
                    {
                        separator5 = true;
                        position5++;
                    }
                    else
                    {
                        break;
                    }
                }

                if (!hasDigit5)
                {
                    valid5 = false;
                    break;
                }

                result5 += operationSign5 * numberSign5 * number5;
                hasNumber5 = true;

                while (position5 < expression5.Length &&
                       (expression5[position5] == ' ' || expression5[position5] == '\t'))
                {
                    position5++;
                }

                if (position5 == expression5.Length)
                {
                    break;
                }

                if (expression5[position5] == '+')
                {
                    operationSign5 = 1;
                }
                else if (expression5[position5] == '-')
                {
                    operationSign5 = -1;
                }
                else
                {
                    valid5 = false;
                    break;
                }

                position5++;

                if (position5 == expression5.Length)
                {
                    valid5 = false;
                }
            }

            if (valid5 && hasNumber5)
            {
                Console.WriteLine("Expression result: " + result5);
            }
            else
            {
                Console.WriteLine("Invalid expression");
            }
        }
    }
}

