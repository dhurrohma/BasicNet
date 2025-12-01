using Algorithm4sd7;

internal class Program
{
    static void Main(string[] args)
    {
        bool isRunning = true;

        while (isRunning)
        {
            Console.Clear();
            Console.WriteLine("Pilih Soal Algoritma:");
            Console.WriteLine("4. Buat algoritma Sorting (pengurutan) dari angka terkecil ke terbesar");
            Console.WriteLine("5. Buat algoritma untuk menampilkan bilangan prima");
            Console.WriteLine("6. Buat algoritma untuk menentukan apakah kata tersebut kata cermin atau bukan");
            Console.WriteLine("7. Buat algoritma untuk membalik kata dari belakang");

            string pilihan = Console.ReadLine();

            if (pilihan == "4")
            {
                Sorting sorting = new Sorting();
                sorting.SelectionSort();
            }
            else if (pilihan == "5")
            {
                Prime prime = new Prime();
                prime.PrimeNumber();
            }
            else if (pilihan == "6")
            {
                Palindrome palindrome = new Palindrome();
                palindrome.CheckPalindrome();
            }
            else if (pilihan == "7")
            {
                Reverse reverse = new Reverse();
                reverse.ReverseWord();
            }
            else
            {
                Console.WriteLine("Pilihan tidak valid.");
            }

            Console.Write("\nIngin kembali ke menu? (Y/N): ");
            string kembali = Console.ReadLine().ToUpper();

            if (kembali != "Y")
            {
                isRunning = false;
            }
        }


        Console.WriteLine("\nProgram selesai. Tekan ENTER untuk keluar...");
        Console.ReadLine();
    }
}