
public class Category
{
    public int Id {get; set;}
    public string Name {get; set;} = "";
    public DateTime CreatedAt {get; set;}

    private static List<Category> _categories = new ();

    public static List<Category> GetCategories()
    {
        return _categories;
    }

    public static List<Category> GetCategoriesByName(string name)
    {
        var filteredCategories = _categories
            .Where(category => category.Name.ToLower().Contains(name.ToLower()))
            .ToList();

        return filteredCategories;
    }

    public static List<Category> GetCategoriesById(int id)
    {
        var filteredCategories = _categories
            .Where(category => category.Id == id)
            .ToList();

        return filteredCategories;
    }

    public static void CreatCategory(int id, string name)
    {
        var category = new Category
        {
            Id = id,
            Name = name,
            CreatedAt = DateTime.Now
        };

        _categories.Add(category);
    }
    public static void CreatCategory(string name)
    {
        int id = _categories.Count + 1;
        var category = new Category
        {
            Id = id,
            Name = name,
            CreatedAt = DateTime.Now
        };

        _categories.Add(category);
    }

    public static void GetCategoryByDate(DateTime date)
    {
        List<Category> filteredCategories = _categories
            .Where(category => category.CreatedAt.Date == date.Date)
            .ToList();
    }

    public static void DeleteCategory(int id)
    {
        var category = _categories.FirstOrDefault(c => c.Id == id);
        if (category != null)
        {
            _categories.Remove(category);
        }   
    }

    internal static void CreatPost(string v)
    {
        throw new NotImplementedException();
    }
}