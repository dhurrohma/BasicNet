namespace ASPNET1sd3.Models
{
    public class OddClass : BaseClass
    {
        public override List<int> Find(List<int> numbers)
        {
            return numbers.Where(n => n % 2 != 0).ToList();
        }
    }
}
