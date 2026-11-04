
using LINQ.DataSources;
using LINQ.Models;
using System.Drawing;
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
        }
    }
}
