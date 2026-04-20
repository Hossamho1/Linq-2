using LINQ.DataSources;
using LINQ.Models;

namespace LINQ;

internal class Program
{
	static void Main(string[] args)
	{


		var result = Source.ProductList
			.OrderBy(x => x.UnitPrice)
			.Take(3)
			.ToList();

		foreach (var product in result)
		{
			Console.WriteLine($"Product: {product.ProductName}, Price: {product.UnitPrice}");
		}


		int pageSize = 5;
		int pageNumber = 2;

		var pagedResult = Source.ProductList
			.OrderBy(x => x.ProductID)
			.Skip((pageNumber - 1) * pageSize)
			.Take(pageSize)
			.ToList();

		foreach (var product in result)
		{
			Console.WriteLine($"ID: {product.ProductID}, Name: {product.ProductName}");
		}




		var resultOfPrice = Source.ProductList
			.OrderBy(x => x.UnitPrice)
			.TakeWhile(x => x.UnitPrice < 25)
			.ToList();

		foreach (var product in resultOfPrice)
		{
			Console.WriteLine($"Product: {product.ProductName}, Price: {product.UnitPrice}");
		}


		bool areAllSeafoodInStock = Source.ProductList
			.Where(p => string.Equals(p.Category, "Seafood", StringComparison.OrdinalIgnoreCase))
			.All(p => p.UnitsInStock > 0);




		int[] ids = { 3, 9, 13, 18 };

		var check =ids.Contains(9);


		var result3 = Source.ProductList
			.GroupBy(c => c.Category)
			.Select(g => new
			{
				CategoryName = g.Key,
				productCount = g.Count()
			});
		foreach (var product in result3)
		{
			 Console.WriteLine($"Category: {product.CategoryName}, Product Count: {product.productCount}");
		}

		var result4= Source.ProductList
		.GroupBy(c => (c.Category))
		.Select(g => new
		{
			CategoryName = g.Key,
			productName= g.Select(p => p.ProductName).ToList()
		});

		foreach (var product in result4)
		{
			Console.WriteLine($"Category: {product.CategoryName}, Product Names: {string.Join(", ", product.productName)}");

		}




		var result5 = Source.ProductList
		.GroupBy(c => (c.Category))
		.Where(g => g.Count() >= 3)
		.Select(g => new
		{
			CategoryName = g.Key,
			productName = g.Select(p => p.ProductName).ToList()
		});

		var database = Source.CustomerList;

		var result6 = from c in database
					  group c by c.City into g
					  let totalValue = g.Sum(c => c.Orders.Sum(o => o.Total)) 
					  select new
					  {
						  city = g.Key,
						  count = g.Count(),
						  TotalOrderValue= totalValue
					  };


		var cheapestPrice = Source.ProductList.Min(p => p.UnitPrice);
		var mostExpensivePrice = Source.ProductList.Max(p => p.UnitPrice);


		var distinct = Source.ProductList.Select(p => p.Category).Distinct();

		int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
		int[] setB = { 3, 6, 9, 12, 15, 13 };

		var result = setA.Except(setB);


		string[] list1 = { "Germany", "France", "UK", "Spain" };
		string[] list2 = { "france", "SPAIN", "Italy" };

		var result2 = list1.Intersect(list2, StringComparer.OrdinalIgnoreCase);


		var resulat9= Source.ProductList.ToDictionary(p => p.ProductID)
			.Where(kv => kv.Key==18)
			.Select(kv => kv.Value);



		var resulat10 = Source.ProductList
			.First(p => p.UnitPrice >50);


		var resulat11 = Source.ProductList
	.FirstOrDefault(p => p.UnitPrice > 500);



		var multiplicationTable7 = Enumerable.Range(1, 12)
			.Select(i => new
			{
				Formula = $"7 x {i}",
				Result = 7 * i
			});

		foreach (var row in multiplicationTable7)
		{
			Console.WriteLine($"{row.Formula} = {row.Result}");
		}


		var evenNumbers = Enumerable.Range(1, 30) 
	.Where(n => n % 2 == 0)          
	.ToList();

		Console.WriteLine(string.Join(", ", evenNumbers));



		var first3Products = Source.ProductList.Take(3).Select(p => p.ProductName);
		var first3Companies = Source.CustomerList.Take(3).Select(c => c.CompanyName);

		var combined = first3Products.Concat(first3Companies);

		foreach (var item in combined)
		{
			Console.WriteLine(item);
		}

		var productNames = Source.ProductList.Select(p => p.ProductName);
		var customerCompanies = Source.CustomerList.Select(c => c.CompanyName);

		var salesInfo = productNames.Zip(customerCompanies,
						(product, company) => $"{product} sold to {company}");

		foreach (var info in salesInfo)
		{
			Console.WriteLine(info);
		}
	}
}
