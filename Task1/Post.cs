
public class Post
{
    public int Id {get; set;}
    public string Title {get; set;} = "";
    public string Description {get; set;} = "";
    public DateTime CreatedAt {get; set;}
    public int Category {get; set;}

    private static List<Post> _posts = new ();

    public static List<Post> GetPosts()
    {
        return _posts;
    }

    public static void CreatPost(string title, string description, int categoryId)
    {
        var post = new Post
        {
            Id = _posts.Count + 1,
            Title = title,
            Description = description,
            CreatedAt = DateTime.Now,
            Category = categoryId
        };

        _posts.Add(post);
    }

    public static List<Post> GetPostsByName(string name)
    {
        var filteredPosts = _posts
            .Where(post => post.Title.ToLower().Contains(name.ToLower()))
            .ToList();

        return filteredPosts;
    }

    public static List<Post> GetPostById(int id)
    {
        var filteredPosts = _posts
            .Where(post => post.Id == id)
            .ToList();

        return filteredPosts;
    }

    public static List<Post> GetPostByDate(DateTime date)
    {
        List<Post> filteredPosts = _posts
            .Where(post => post.CreatedAt.Date == date.Date)
            .ToList();

        return filteredPosts;
    }

    public static List<Post> GetPostByCategoryId(int categoryId)
    {
        List<Post> filteredPosts = _posts
            .Where(post => post.Category == categoryId)
            .ToList();

        return filteredPosts;
    }

    public static void DeletePost(int id)
    {
        var post = _posts.FirstOrDefault(p => p.Id == id);
        if (post != null)
        {
            _posts.Remove(post);
        }
    }
}