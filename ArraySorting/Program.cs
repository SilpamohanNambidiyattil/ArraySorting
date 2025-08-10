using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArraySorting
{
    class InsertionSort
    {
        public static void Main()
        {
            int n;
            Console.WriteLine("Enter the  Array Limits");
            n = Convert.ToInt32(Console.ReadLine());
            int[] A = new int[n];
            Console.WriteLine("Enter Array Elements");
            for(int i = 0; i < n; i++)
            {
                A[i] = Convert.ToInt32(Console.ReadLine());
            }
            for(int i = 0; i < n; i++)
            {
                for(int j = i + 1; j < n; j++)
                {
                    if (A[i] > A[j])
                    {
                        int t;
                        t = A[i];
                        A[i] = A[j];
                        A[j] = t;
                    }
                }
                //Console.WriteLine(A[i]);
            }
            Console.WriteLine("Sorted Array");
            for(int i = 0; i < n; i++)
            {
                Console.Write(A[i]);
            }
            Console.ReadKey();
        }
    }
}
