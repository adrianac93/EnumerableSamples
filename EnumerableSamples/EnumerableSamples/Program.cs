using EnumerableSamples;

Console.WriteLine("================");
Console.WriteLine("Enumerables");
Console.WriteLine("================");

#region List
//Console.WriteLine("*** List<T> ***");
//var products = new List<Product>
//{
//    new Product { Id = 1, Name = "Coca Cola", Price = 1.40M },
//    new Product { Id = 2, Name = "Milk", Price = 1.50M },
//    new Product { Id = 3, Name = "iPhone", Price = 600M },
//    new Product { Id = 4, Name = "iWatch", Price = 700M },
//};

//Console.WriteLine("Original list =>");
//for (int i = 0; i < products.Count; i++)
//{
//    Console.WriteLine(products[i]);
//}

//Console.WriteLine("Ordered list =>");
//products = products.OrderByDescending(p => p.Price).ToList();
//for (int i = 0; i < products.Count; i++)
//{
//   Console.WriteLine(products[i]);
//}

#endregion

#region Dictionary1
//Console.WriteLine("*** Dictionary<TKey, TValue> ***");
//var fruits = new Dictionary<string, int>
//{
//    { "Manzana", 10 },
//    { "Pera", 12 },
//    { "Sandía", 7 },
//    { "Uva", 30 },
//    { "Aguacate", 13 },
//    { "Kiwi", 4 }
//};

//if (fruits.ContainsKey("Limón"))
//{
//   fruits["Limón"] += 20;
//}
//else
//{
// fruits.Add("Limón", 20);
//}

//foreach (var fruit in fruits)
//{
//   Console.WriteLine($"{fruit.Key} => {fruit.Value}");
//}
#endregion

#region Dictionary2
Console.WriteLine("*** Dictionary<TKey, TValue> ***");
var products = new Dictionary<int, Product>
{
    { 1, new Product { Id = 1, Name = "Coca Cola", Price = 1.40M } },
    { 2, new Product { Id = 2, Name = "Milk", Price = 1.50M } },
    { 3, new Product { Id = 3, Name = "iPhone", Price = 600M } },
    { 4, new Product { Id = 4, Name = "iWatch", Price = 700M } },
};

if (products.ContainsKey(5))
{
    products[5].Price *= 1.10M;
}
else
{
    products.Add(5, new Product { Id = 5, Price = 34.45M, Name = "Shirt" });
}

foreach (var product in products)
{
    Console.WriteLine($"{product.Key} => {product}");
}
#endregion