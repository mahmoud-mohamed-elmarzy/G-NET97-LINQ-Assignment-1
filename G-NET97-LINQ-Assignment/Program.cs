
using LINQ.DataSources;
using LINQ.Models;
using System.Drawing;
using System.Numerics;
using static LINQ.DataSources.Source;

namespace G_NET97_LINQ_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 1.Get all products from the "Seafood" category.Print each product's name and price.

            //var resulte = ProductList.Where(p => p.Category == "Seafood");
            //foreach (var item in resulte)
            //    Console.WriteLine($"name : {item.ProductName} price: {item.ProductID}");

            //2. Get a list of only the product names from ProductList. Print each name.

            //var resulte = ProductList.Select(p => p.ProductName);
            //foreach (var name in resulte)
            //    Console.WriteLine($"name : {name}");


            //   3.Sort all products by UnitPrice(ascending). Print each product's name and price.
            //var resulte = ProductList.OrderByDescending(p => p.UnitPrice);
            //foreach (var p in resulte)
            //    Console.WriteLine($"name : {p.ProductName} price : {p.UnitPrice}");



            //4. Get all products where UnitPrice is between 10 and 30
            //var resulte = ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);


            //5. Get all products that are in stock (UnitsInStock > 0) and belong to the "Condiments" category.

            //var resulte = ProductList.Where(p => p.UnitsInStock > 0&&p.Category== "Condiments");



            /*             
             6. Create a new anonymous type with three properties:
            ● Name → the product name
            ● Price → the unit price
            ● StockStatus → a string: "Available" if UnitsInStock > 0,
            otherwise "Out of Stock"
            ● Print the result.
             */

            //var resulte = ProductList.Select(p => new
            //{
            //    Name = p.ProductName,
            //    Price = p.UnitPrice,
            //    StockStatus = p.UnitsInStock > 0 ? "Available" : "out os stock",
            //});
            //foreach (var cp in resulte)
            //    Console.WriteLine($"Name: {cp.Name}, Price: {cp.Price}, Status: {cp.StockStatus}");


            //7. Print each product's name along with its position (1-based) in the list. Expected format: 1.Chai, 2.Chang, etc.

            //var resulte = ProductList.Select((p,index)=>new { index=index+1,name=p.ProductName});
            //foreach (var p in resulte)
            //    Console.WriteLine($"{p.index} - name : {p.name}");


            //8.Sort ProductList by Category ascending, then within each category, sort by UnitPrice descending.

            //var resulte = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.Category);


            //9. Get all products from the "Beverages" category, sorted by  UnitsInStock descending. Print name and stock.

            //var resulte = ProductList.Where(p => p.Category == "Beverages").OrderByDescending(p => p.UnitsInStock);
            //foreach (var item in resulte)
            //{
            //    Console.WriteLine($"name : {item.ProductName}  UnitsInStock: {item.UnitsInStock}");
            //}

            //10. Using QUERY SYNTAX with a compound from clause, list    all orders placed in 1997 or later showing CustomerID and OrderDate.

            //var orders = from c in CustomerList
            //             from o in c.Orders
            //             where o.OrderDate >= new DateTime(1997, 1, 1)
            //             select new { c.CustomerID, o.OrderDate };


            //11. Show position number alongside ProductName

            //var resulte = ProductList.Select((p, index) => new { Position = index + 1,Name = p.ProductName });
            //foreach (var item in resulte)
            //{
            //    Console.WriteLine($"{item.Position}. {item.Name}");
            //}


            /*
             
             12. Sort first by-word length and then by a
            case-insensitive sort of the words in an array.

            String [] Arr = {"aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry"};
             */
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var resulte = Arr.OrderBy(a => a.Length).ThenBy(a => a, StringComparer.OrdinalIgnoreCase);


            /*
             
             13. Create a list of all digits in the array whose second
            letter is 'i' that is reversed from the order in the
            original array.
             */

            //string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = digits
            //    .Where(w => w.Length > 1 && w[1] == 'i')
            //    .Reverse();
            //foreach (var i in result)
            //    Console.WriteLine(i);

        }
    }
}
