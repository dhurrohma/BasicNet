using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algorithm4sd7
{
    public class Sorting
    {
        public void SelectionSort()
        {
            Console.WriteLine("Masukkan maksimal jumlah angka: ");
            string MaxVal = Console.ReadLine();
            int MAX_VAL = int.Parse(MaxVal);
            int[] aNumbers = new int[MAX_VAL];
            for (int i = 0; i < MAX_VAL; i++)
            {
                Console.Write($"Masukkan angka ke-{i + 1}: ");
                aNumbers[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("=== Sorting Ascending (Selection Sort) ===");
            Console.WriteLine("Data sebelum diurutkan:");
            PrintArray(aNumbers);

            for (int i = 0; i < MAX_VAL - 1; i++)
            {
                int minIndex = i;

                // cari nilai terkecil di sisa array
                for (int j = i + 1; j < MAX_VAL; j++)
                {
                    if (aNumbers[j] < aNumbers[minIndex])
                    {
                        minIndex = j;
                    }
                }

                // tukar posisi
                int temp = aNumbers[minIndex];
                aNumbers[minIndex] = aNumbers[i];
                aNumbers[i] = temp;
            }

            Console.WriteLine("\nData setelah diurutkan (terkecil ke terbesar):");
            PrintArray(aNumbers);
        }

        static void PrintArray(int[] arr)
        {
            foreach (var num in arr)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();
        }
    }
}
