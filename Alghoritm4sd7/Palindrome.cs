using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algorithm4sd7
{
    public class Palindrome
    {
        public void CheckPalindrome()
        {
            Console.WriteLine("Masukkan sebuah kata atau kalimat: ");
            string input = Console.ReadLine();
            string processedInput = new string(input.Where(c => !char.IsWhiteSpace(c)).ToArray()).ToLower();
            char[] charArray = processedInput.ToCharArray();
            Array.Reverse(charArray);
            string reversedInput = new string(charArray);
            if (processedInput == reversedInput)
            {
                Console.WriteLine($"\"{input}\" adalah kata cermin.");
            }
            else
            {
                Console.WriteLine($"\"{input}\" bukan kata cermin.");
            }
        }
    }
}
