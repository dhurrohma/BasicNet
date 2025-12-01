using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algorithm4sd7
{
    public class Reverse
    {
        public void ReverseWord()
        {
            Console.WriteLine("Masukkan kalimat: ");
            string input = Console.ReadLine();
            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Array.Reverse(words);
            string output = string.Join(" ", words);
            Console.WriteLine($"Output: ");
            Console.WriteLine(output);
        }
    }
}
