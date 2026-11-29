using LINQ.DataSources;
using LINQ.Models;

namespace LINQ_Assignment02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question10 

            //var result10 = Source.ProductList.Sum(p => p.UnitsInStock);
            //  Console.WriteLine(result10);


            #endregion

            #region Question11 

            //var cheapest = Source.ProductList.Min(p => p.UnitPrice);
            //var mostExpensive = Source.ProductList.Max(p => p.UnitPrice);
            //Console.WriteLine(cheapest);
            //Console.WriteLine(mostExpensive);
            #endregion

            #region Question16 

            //var result16 = Source.ProductList.First(p => p.UnitPrice > 50);
            //Console.WriteLine(result16);

            #endregion

            #region Question17

            //var result17 = Source.ProductList.FirstOrDefault(p => p.UnitPrice > 500);

            //Console.WriteLine(result17);

            #endregion
        
    }
    }
}
