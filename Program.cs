namespace jagged
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tao mang NxM");
            Console.Write("Nhap N: ");
            int N=Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap M: ");
            int M=Convert.ToInt32(Console.ReadLine());
            int[,] a = new int[N, M];
            Random rd= new Random();
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < M; j++)
                {
                    a[i, j] = rd.Next(0, 100);
                    Console.Write(a[i,j]+" ");
                }
                Console.WriteLine();
            }

            Console.Write("Nhap hang ban muon in: ");
            int row=Convert.ToInt32(Console.ReadLine());
            printrow(a, row);

            Console.Write($"\nSo lon nhat trong ma tran: {max(a)}");

            Console.Write("\nNhap hang ban muon tim so be nhat: ");
            int minrow=Convert.ToInt32(Console.ReadLine());
            Console.Write($"So be nhat trong hang {minrow} la: {mininrow(a,minrow)}");

            Console.WriteLine("\nMa tran chuyen vi: ");
            int[,] transpose = newarray(a);
            for (int i = 0;i<transpose.GetLength(0);i++)
            {
                for (int j=0;j<transpose.GetLength(1);j++)
                {
                    Console.Write(transpose[i,j]+" ");
                }
                Console.WriteLine();
            }

            Console.Write("In duong cheo chinh: ");
            maindiagonal(a);

            Console.Write("In duong cheo phu: ");
            seconddiagonal(a);
        }
        static void printrow(int[,] a, int row)
        {
            for (int i=0;i<row;i++)
            {
                if (i == row-1)
                { for (int j = 0; j < a.GetLength(1); j++)
                    { Console.Write(a[i, j] + " "); }
                }
            }
        }
        static int max(int [,] a)
        {
            int max = a[0,0];
            for (int i=0; i<a.GetLength(0);i++)
            {
                for (int j=0;  j<a.GetLength(1); j++)
                {
                    if (a[i,j] > max)
                    {
                        max=a[i,j];
                    }
                }
            }    
            return max;
        }
        static int mininrow(int [,] a, int row)
        {
            int min=a[0,0];
            for (int i=0; i<row;i++)
            {
                if(i==row-1)
                {
                    for (int j=0; j<a.GetLength(1);j++)
                    {
                        if(a[i,j] < min)
                        {
                            min=a[i,j];
                        }
                    }
                }
            }
            return min;
        }
        static int[,]newarray(int[,] a)
        {
            int rows= a.GetLength(0);
            int cols= a.GetLength(1);
            int[,] transpose = new int[rows, cols];
            for (int i=0; i<a.GetLength(0);i++)
            {
                for (int j=0; j< a.GetLength(1);j++)
                {
                    transpose[i,j] = a[j, i];
                }
            }
            return transpose;
        }
        static void maindiagonal (int [,] a)
        {
            for (int i=0;i< a.GetLength(0);i++)
            {
                for (int j=0; j< a.GetLength(1);j++)
                {
                    if (i==j)
                    {
                        Console.Write(a[i,j]+" ");
                    }
                }
            }
            Console.WriteLine();
        }
        static void seconddiagonal(int [,] a)
        {
            int x = a.GetLength(0) - 1;
            for (int i=0;i<a.GetLength(0);i++)
            {
                for (int j=a.GetLength (1)-1;j>=0;j--)
                {
                    if (i + j==x)
                    { Console.Write(a[i, j] + " "); }
                }
            }
            Console.WriteLine();
        }
    }
}
