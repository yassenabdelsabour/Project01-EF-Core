using Project01_EF_Core.Context;

namespace Project01_EF_Core
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ITIG01DbContext dbContext = new ITIG01DbContext();
        }
    }
}
