
using LINQ.DataSources;
using LINQ.Models;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Numerics;
using static LINQ.DataSources.Source;
namespace G_NET97_LINQ_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1. Get top 3 most expensive products
            //var top3Expensive = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);

            //2. show page 2 of products, with page size = 5

            //int productpage = 2;
            //int productsize = 5;
            //var resulte = ProductList.Skip((productpage - 1) * productsize).Take(productsize);

            //3. Take products from the list as long as Their UnitPrice is less than $25(list is ordered by price).
            //var resulte = ProductList.TakeWhile(p => p.UnitPrice <= 25);

            //4. Check if ALL products in the "Seafood" category are in stock
            //bool resulte = ProductList.Where(p => p.Category == "Seafood").All(p=>p.UnitsInStock>0);

            /*
             5. Check if the ID list contains 9
            int[] ids = { 3, 9, 13, 18 };
             */
            //int[] ids = { 3, 9, 13, 18 };
            //bool result = ids.Contains(9);

            //6.Group all products by Category and print each group with its product count.
            //var categoryGroups = ProductList.GroupBy(p => p.Category);
            //foreach (var group in categoryGroups)
            //{
            //    Console.WriteLine($"Category: {group.Key}, Count: {group.Count()}");
            //}

            //7. Group products by Category and project only product names per  group

            //var resulte = ProductList.GroupBy(p => p.Category).Select(g => new { name = g.Select(p => p.ProductName) });

            //8. Find all categories that have MORE THAN 3 products
            //var resulte = ProductList.GroupBy(p => p.Category).Where(p=>p.Count()>3).Select(p=>p.Key);

            //9. Using QUERY SYNTAX, group customers by Country, and for each  group select { Country, Count, TotalOrderValue }.
            //    var resulte= from c in CustomerList
            //                 group c by c.Country into g
            //                 select new
            //                 {
            //                     Country = g.Key,
            //                     Count = g.Count(),
            //                     TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
            //                 };

            //10. Calculate the total number of units in stock across all products
            //var resulte = ProductList.Sum(p=>p.UnitsInStock);

            //11. Find the CHEAPEST and MOST EXPENSIVE product prices
            //decimal resulte01 = ProductList.Max(p=>p.UnitPrice);
            //decimal resulte02 = ProductList.Min(p=>p.UnitPrice);

            //12. Get a distinct list of all product categories
            //var resulte = ProductList.Select(p => p.Category).Distinct();

            /*
             
             13. find product IDs that are in setA but NOT in setB
                int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
                int[] setB = { 3, 6, 9, 12, 15, 13 };
             
             */

            //int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] setB = { 3, 6, 9, 12, 15, 13 };
            //var resulte = setA.Except(setB);


            /*
             14. Find countries that appear in list1 but NOT in list2
            (case-insensitive).
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
             */
            //string[] list1 = { "Germany", "France", "UK", "Spain" };
            //string[] list2 = { "france", "SPAIN", "Italy" };
            //var resulte = list1.Except(list2, StringComparer.OrdinalIgnoreCase);


            //15. Build a Dictionary<int, Product> keyed by ProductID. Then retrieve and print the product with ID = 18.
            //var resulte = ProductList.ToDictionary(p => p.ProductID);
            //var productID = resulte[18];
            //Console.WriteLine(productID.ProductName);


            //16. Get the first product whose price is greater than $50.
            //var resulte = ProductList.First(p => p.UnitPrice >= 50);

            //17. Try to get the first product with a price > $500. it returns nullinstead of throwing.
            //var resulte = ProductList.FirstOrDefault(p => p.UnitPrice >= 500);

            //18. Generate a multiplication table row for 7
            //var restulte = Enumerable.Range(1, 10).Select(i=>i*7);

            //19. Generate even numbers between 1 and 30.
            //var resulte = Enumerable.Range(1, 30).Where(i=>i%2==0);

            //20. Concatenate the first 3 product names with the first 3 customer company names into a single sequence.

            //var resulte = ProductList.Take(3).Select(p => p.ProductName).Concat(CustomerList.Take(3).Select(c => c.CustomerName));

            //21. Pair each product with a customer (by position) and produce a string "ProductName sold to CompanyName".
            //var resulte = ProductList.Zip(CustomerList, (p, c) => $"{p.ProductName} sold to {c.CustomerName}");
        }
    }
}
