using System;

class Program
{
    static void Main(string[] args)
    {
        int choice = -1;
        while (choice != 0)
        {
            Console.WriteLine("Menu:");
            Console.WriteLine("1. Print the rectangle");
            Console.WriteLine("2. Print the square triangle (4 types)");
            Console.WriteLine("3. Print isosceles triangle");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    PrintRectangle(3, 7); // 3 dòng, 7 cột
                    break;
                case 2:
                    Console.WriteLine("Square triangle, bottom-left:");
                    PrintSquareTriangleBottomLeft(5);

                    Console.WriteLine("Square triangle, top-left:");
                    PrintSquareTriangleTopLeft(5);

                    Console.WriteLine("Square triangle, bottom-right:");
                    PrintSquareTriangleBottomRight(5);

                    Console.WriteLine("Square triangle, top-right:");
                    PrintSquareTriangleTopRight(5);
                    break;
                case 3:
                    PrintIsoscelesTriangle(5);
                    break;
                case 0:
                    Console.WriteLine("Exit program.");
                    break;
                default:
                    Console.WriteLine("Invalid choice, please try again!");
                    break;
            }
        }
    }

    // Hình chữ nhật
    static void PrintRectangle(int rows, int cols)
    {
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write("* ");
            }
            Console.WriteLine();
        }
    }

    // Tam giác vuông bottom-left
    static void PrintSquareTriangleBottomLeft(int size)
    {
        for (int i = 1; i <= size; i++)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write("* ");
            }
            Console.WriteLine();
        }
    }

    // Tam giác vuông top-left
    static void PrintSquareTriangleTopLeft(int size)
    {
        for (int i = size; i >= 1; i--)
        {
            for (int j = 1; j <= i; j++)
            {
                Console.Write("* ");
            }
            Console.WriteLine();
        }
    }

    // Tam giác vuông bottom-right
    static void PrintSquareTriangleBottomRight(int size)
    {
        for (int i = 1; i <= size; i++)
        {
            // In khoảng trắng trước
            for (int space = 1; space <= size - i; space++)
            {
                Console.Write("  ");
            }
            // In *
            for (int j = 1; j <= i; j++)
            {
                Console.Write("* ");
            }
            Console.WriteLine();
        }
    }

    // Tam giác vuông top-right
    static void PrintSquareTriangleTopRight(int size)
    {
        for (int i = size; i >= 1; i--)
        {
            // In khoảng trắng trước
            for (int space = 1; space <= size - i; space++)
            {
                Console.Write("  ");
            }
            // In *
            for (int j = 1; j <= i; j++)
            {
                Console.Write("* ");
            }
            Console.WriteLine();
        }
    }

    // Tam giác cân
    static void PrintIsoscelesTriangle(int size)
    {
        for (int i = 1; i <= size; i++)
        {
            // In khoảng trắng trước
            for (int space = 1; space <= size - i; space++)
            {
                Console.Write("  ");
            }
            // In *
            for (int j = 1; j <= 2 * i - 1; j++)
            {
                Console.Write("* ");
            }
            Console.WriteLine();
        }
    }
}
