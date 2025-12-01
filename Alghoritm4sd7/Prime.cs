using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algorithm4sd7
{
    public class Prime
    {
        public void PrimeNumber()
        {
            Console.WriteLine("Masukkan maksimal bilangan prima yang dicari: ");
            string MaxVal = Console.ReadLine();
            int MaxInt = int.Parse(MaxVal);

            List<int> primeNumbers = new List<int>();
            for (int num = 2; num < MaxInt; num++)
            {
                bool isPrime = true;
                for (int i = 2; i <= Math.Sqrt(num); i++)
                {
                    if (num % i == 0)
                    {
                        isPrime = false;
                        break;
                    }
                }
                if (isPrime)
                {
                    primeNumbers.Add(num);
                }
            }

            Console.WriteLine($"Bilangan prima dari 0 sampai ${MaxVal} yaitu: ");
            foreach (var prime in primeNumbers)
            {
                Console.Write(prime + " ");
            }
        }
    }
}
