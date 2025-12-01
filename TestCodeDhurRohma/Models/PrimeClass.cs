namespace ASPNET1sd3.Models
{
    public class PrimeClass : BaseClass
    {
        private bool IsPrime(int number)
        {
            if (number <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        public override List<int> Find(List<int> numbers)
        {
            return numbers.Where(n => IsPrime(n)).ToList();
        }
    }
}
