

Cache<string>.AddItem("Muhammad");
Cache<int>.AddItem(16);

Console.WriteLine(Cache<string>.GetItems()[0]);
Console.WriteLine(Cache<int>.GetItems()[0]);

Cache<string>.RemoveItem(x => x == "Muhammad");

Console.WriteLine("Items left: " + Cache<string>.GetItems().Count);