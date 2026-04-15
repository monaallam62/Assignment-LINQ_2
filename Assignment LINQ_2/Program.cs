using static Assignment_LINQ_2.DataSource.Source;
using Assignment_LINQ_2.Models;
namespace Assignment_LINQ_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
                        #region Q1
            //var exProducts = Source.ProductList.OrderByDescending(n => n.UnitPrice).
            //                                    Take(3);
            //foreach (var exProduct in exProducts) { 
            //       Console.WriteLine(exProduct);
            //}
            #endregion

            #region Q2
            //var productPage1 = Source.ProductList.Take(5);
            //var productPage2 = Source.ProductList.Skip(5).Take(5);

            //Console.WriteLine("Page 1");
            //foreach (var product in productPage1)
            //{   
            //    Console.WriteLine(product);
            //}

            //Console.WriteLine("Page 2");
            //foreach (var product in productPage2)
            //{              
            //    Console.WriteLine(product);
            //}
            #endregion

            #region Q3
            //var products = Source.ProductList.TakeWhile(n => n.UnitPrice < 25)
            //                                 .OrderBy(n => n.UnitPrice);

            //foreach (var product in products) 
            //{ 
            //    Console.WriteLine(product);
            //}
            #endregion

            #region Q4
            //bool allInStock = Source.ProductList.Where(n => n.Category == "Seafood")
            //                                     .All(n => n.UnitsInStock > 0);
            //if (allInStock) // True
            //    Console.WriteLine("All Seafood are in Stock");
            //else // False
            //    Console.WriteLine("Not all Seafood are in Stock");
            #endregion

            #region Q5
            //int[] ids = { 3, 9, 13, 18 };

            //bool listContain9 = ids.Contains(9);
            //Console.WriteLine(listContain9);
            #endregion

            #region Q6
            //var groupedCategory = Source.ProductList.GroupBy(x => x.Category);

            //foreach (var group in groupedCategory) { 

            //    Console.WriteLine($"Category: {group.Key}");
            //    Console.WriteLine($"Count: {group.Count()}");                
            //}
            #endregion

            #region Q7
            //var groupedCategory = Source.ProductList.GroupBy(x => x.Category);

            //foreach (var group in groupedCategory) { 
            //    Console.WriteLine($"Category: {group.Key}");

            //    foreach (var product in group)
            //    {
            //        Console.WriteLine(product.ProductName);
            //    }          
            //}
            #endregion

            #region Q8
            //var moreThan3Produects = Source.ProductList.GroupBy(n => n.Category).
            //                                            Where(g => g.Count() > 3).
            //                                            Select(g => g.Key);

            //foreach(var category in moreThan3Produects)
            //{
            //    Console.WriteLine(category);
            //}
            #endregion

            #region Q9
            //var customers = from c in Source.CustomerList
            //                group c by c.Country into cGroup
            //                select new
            //                {
            //                    Country = cGroup.Key,
            //                    Count = cGroup.Count(),
            //                    TotalOrderValue = cGroup.Sum(o => o.Orders.Sum(o => o.Total))
            //                };
            //foreach (var customer in customers) { 
            //    Console.WriteLine($"Country: {customer.Country} - Count: {customer.Count} - Total: {customer.TotalOrderValue}");
            //}
            #endregion

            #region Q10
            //int unitsInStock = Source.ProductList.Where(p => p.UnitsInStock > 0).Count();
            //Console.WriteLine(unitsInStock);
            #endregion

            #region Q11
            //decimal cheapestPrice = Source.ProductList.Min(p => p.UnitPrice);
            //decimal mostExpensivePrice = Source.ProductList.Max(p => p.UnitPrice);

            //Console.WriteLine($"The Cheapest: {cheapestPrice}");
            //Console.WriteLine($"The Most Expensive: {mostExpensivePrice}");

            #endregion

            #region Q12
            //var distinctCategory = Source.ProductList.Select(p => p.Category).Distinct();

            //Console.WriteLine("Distinct List: ");
            //foreach (var category in distinctCategory)
            //{
            //    Console.WriteLine(category);
            //}
            #endregion

            #region Q13
            //int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] setB = { 3, 6, 9, 12, 15, 13 };

            //var result = setA.Except(setB);

            //foreach (int i in result) {
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Q14
            //string[] list1 = { "Germany", "France", "UK", "Spain" };
            //string[] list2 = { "france", "SPAIN", "Italy" };

            //var result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);

            //foreach (var item in result) {
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q15
            //var productDictionary = Source.ProductList.ToDictionary(u => u.ProductID);

            //var productSearch = productDictionary[18];
            //Console.WriteLine(productSearch);

            #endregion

            #region Q16
            //var firstGreaterThan50 = Source.ProductList.First(n => n.UnitPrice > 50);
            //Console.WriteLine(firstGreaterThan50);
            #endregion

            #region Q17
            //var firstGreaterThan500 = Source.ProductList.FirstOrDefault(n => n.UnitPrice > 500);
            //Console.WriteLine(firstGreaterThan500);
            #endregion

            #region Q18
            //foreach (var i in Enumerable.Range(0, 11))
            //{
            //    Console.WriteLine($"7 x {i} = {i*7}");
            //}
            #endregion

            #region Q19
            //var evenNumbers = Enumerable.Range(1, 30).Where(n => n % 2 == 0);

            //foreach(var number in evenNumbers)
            //{
            //    Console.WriteLine(number);
            //}
            #endregion

            #region Q20
            //var result = Source.ProductList.Select(n => n.ProductName)
            //                               .Take(3)
            //                               .Zip(Source.CustomerList.Select(n => n.CompanyName).Take(3));

            //foreach (var item in result) { 
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q21
            //var result = Source.ProductList.Select(p => p.ProductName)
            //                                 .Zip(Source.CustomerList.Select(c => c.CompanyName) , (p,c) => $"{p} -sold to-> {c}");
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
        }
    }
}
