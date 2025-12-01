namespace ASPNET1sd3.Models
{
    public class EvenClass : BaseClass
    {
        public override List<int> Find(List<int> numbers)
        {
            return numbers.Where(n => n % 2 == 0).ToList();
        }
    }
}
