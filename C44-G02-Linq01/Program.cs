using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var customers = ListGenerators.LoadCustomers();
        var products = ListGenerators.LoadProducts();

        #region Restriction_Operators
        var q1 = from p in products where p.UnitsInStock == 0 select p;
        foreach (var p in q1) Console.WriteLine(p.ProductName);

        var q2 = from p in products where p.UnitsInStock > 0 && p.UnitPrice > 3.00M select p;
        foreach (var p in q2) Console.WriteLine(p.ProductName);

        string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
        var q3 = digits.Where((d, i) => d.Length < i);
        foreach (var d in q3) Console.WriteLine(d);
        #endregion

        #region Element_Operators
        var q4 = products.First(p => p.UnitsInStock == 0);
        Console.WriteLine(q4.ProductName);

        var q5 = products.FirstOrDefault(p => p.UnitPrice > 1000);
        Console.WriteLine(q5?.ProductName ?? "null");

        int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        var q6 = arr.Where(n => n > 5).Skip(1).First();
        Console.WriteLine(q6);
        #endregion

        #region Aggregate_Operators
        int[] arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        var q7 = arr2.Count(n => n % 2 != 0);
        Console.WriteLine(q7);

        var q8 = from c in customers select new { c.CustomerID, OrderCount = c.Orders.Count() };
        foreach (var c in q8) Console.WriteLine($"{c.CustomerID}: {c.OrderCount}");

        var q9 = from p in products group p by p.Category into g select new { Category = g.Key, Count = g.Count() };
        foreach (var g in q9) Console.WriteLine($"{g.Category}: {g.Count}");

        var q10 = arr2.Sum();
        Console.WriteLine(q10);

        string[] dict = System.IO.File.ReadAllLines("dictionary_english.txt");
        var q11 = dict.Sum(w => w.Length);
        Console.WriteLine(q11);

        var q12 = dict.Min(w => w.Length);
        Console.WriteLine(q12);

        var q13 = dict.Max(w => w.Length);
        Console.WriteLine(q13);

        var q14 = dict.Average(w => w.Length);
        Console.WriteLine(q14);
        #endregion

        #region Ordering_Operators
        var q15 = products.OrderBy(p => p.ProductName);
        foreach (var p in q15) Console.WriteLine(p.ProductName);

        string[] words1 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
        var q16 = words1.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
        foreach (var w in q16) Console.WriteLine(w);

        var q17 = products.OrderByDescending(p => p.UnitsInStock);
        foreach (var p in q17) Console.WriteLine($"{p.ProductName}: {p.UnitsInStock}");

        string[] digits2 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
        var q18 = digits2.OrderBy(d => d.Length).ThenBy(d => d);
        foreach (var d in q18) Console.WriteLine(d);

        var q19 = words1.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
        foreach (var w in q19) Console.WriteLine(w);

        var q20 = products.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
        foreach (var p in q20) Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");

        var q21 = words1.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
        foreach (var w in q21) Console.WriteLine(w);

        var q22 = digits2.Where(d => d[1] == 'i').Reverse();
        foreach (var d in q22) Console.WriteLine(d);
        #endregion

        #region Transformation_Operators
        var q23 = from p in products select p.ProductName;
        foreach (var p in q23) Console.WriteLine(p);

        string[] words2 = { "aPPLE", "BlUeBeRrY", "cHeRry" };
        var q24 = from w in words2 select new { Upper = w.ToUpper(), Lower = w.ToLower() };
        foreach (var w in q24) Console.WriteLine($"{w.Upper} - {w.Lower}");

        var q25 = from p in products select new { p.ProductName, Price = p.UnitPrice };
        foreach (var p in q25) Console.WriteLine($"{p.ProductName}: {p.Price}");

        int[] arr3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        var q26 = arr3.Select((n, i) => new { Number = n, InPlace = (n == i) });
        foreach (var item in q26) Console.WriteLine($"{item.Number}: {item.InPlace}");

        int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
        int[] numbersB = { 1, 3, 5, 7, 8 };
        var q27 = from a in numbersA from b in numbersB where a < b select new { a, b };
        foreach (var pair in q27) Console.WriteLine($"{pair.a} is less than {pair.b}");

        var q28 = from c in customers from o in c.Orders where o.Total < 500.00M select new { c.CustomerID, o.OrderID, o.Total };
        foreach (var order in q28) Console.WriteLine($"{order.CustomerID} - {order.OrderID} - {order.Total}");

        var q29 = from c in customers from o in c.Orders where o.OrderDate >= new DateTime(1998, 1, 1) select new { c.CustomerID, o.OrderID, o.OrderDate };
        foreach (var order in q29) Console.WriteLine($"{order.CustomerID} - {order.OrderID} - {order.OrderDate}");
        #endregion
    }
}
