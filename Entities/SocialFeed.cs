public class Comment
{
    public string Author { get; set; }
    public string Text { get; set; }
    public DateTime Date { get; set; }

    public string DateFormatted => Date.ToString("MMM dd, HH:mm");
}

public class SocialFeed
{
    public string Author { get; set; }
    public string Caption { get; set; }
    public DateTime PublishedDateTime { get; set; }
    public bool IsPublic { get; set; }

    // 🔥 NEW
    public string ImagePath { get; set; }

    public string VisibilityText => IsPublic ? "PUBLIC" : "PRIVATE";
    public string PublishedFormatted => PublishedDateTime.ToString("MMM dd, yyyy hh:mm tt");

    public List<Comment> Comments { get; set; } = new();
}