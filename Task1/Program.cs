
Category.CreatCategory("Test1");
Category.CreatCategory("Test2");

List<Category> categories = Category.GetCategories();

List<Category> filteredByName = Category.GetCategoriesByName("1");

foreach (var category in filteredByName)
{
    System.Console.WriteLine($"{category.Id}\t{category.Name}\t{category.CreatedAt:dd-MM-yyyy HH-mm}");
}

System.Console.WriteLine("-----------------------------------------");

List<Category> filteredByNamess = Category.GetCategoriesByName("2");

foreach (var category in filteredByNamess)
{
    System.Console.WriteLine($"{category.Id}\t{category.Name}\t{category.CreatedAt:dd-MM-yyyy HH-mm}");
}
            