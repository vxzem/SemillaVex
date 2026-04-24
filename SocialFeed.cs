using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using System.Collections.ObjectModel;

namespace SampleAppV2;

[Table("SocialFeeds")]
public class SocialFeed
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Author { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;
    public DateTime PublishedDateTime { get; set; }
    public bool IsPublic { get; set; } = true;
    public string ImagePath { get; set; } = string.Empty;

    // [Ignore] = SQLite skips these — they can't be stored in a column
    [Ignore]
    public string PublishedFormatted =>
        PublishedDateTime.ToString("MMMM dd, yyyy hh:mm tt");

    [Ignore]
    public ObservableCollection<Comment> Comments { get; set; } = new();
}
