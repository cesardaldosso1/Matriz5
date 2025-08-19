using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] ss = Console.ReadLine().Split(' ');
            int N, M;
            N = int.Parse(ss[0]);
            M = int.Parse(ss[1]);
            int[,] A = new int[N, M];
            int[,] B = new int[N, M];
            int[,] C = new int[N, M];


            for (int i = 0; i < N; i++)
            {
                string[] s = Console.ReadLine().Split(' ');
                for (int j = 0; j < M; j++)
                {
                    A[i, j] = int.Parse(s[j]);
                }
            }


            for (int i = 0; i < N; i++){
                string []s = Console.ReadLine().Split(' ');
                for (int j = 0; j < M; j++){
                    B[i, j] = int.Parse(s[j]);
                }
            }

            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < M; j++)
                {
                    C[i, j] = A[i, j] + B[i, j];
                    Console.Write(C[i, j].ToString()+" ");
                }
                Console.WriteLine();
            }
        }
    }
}