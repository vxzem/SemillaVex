using System.Collections.ObjectModel;

namespace SampleAppV2;

public partial class PostDetailModal : ContentPage
{
    // 🔥 STATIC HOLDER
    public static SocialFeed SelectedPost { get; set; }

    public ObservableCollection<Comment> Comments { get; set; }

    public PostDetailModal()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (SelectedPost != null)
        {
            Comments = new ObservableCollection<Comment>(SelectedPost.Comments);

            BindingContext = new
            {
                SelectedPost.Author,
                SelectedPost.Caption,
                SelectedPost.PublishedFormatted,
                Comments
            };
        }
    }

  

    private void OnSendClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CommentEntry.Text))
            return;

        var newComment = new Comment
        {
            Author = "You",
            Text = CommentEntry.Text,
            Date = DateTime.Now
        };

        Comments.Add(newComment);

        // 🔥 FIX HERE
        SelectedPost.Comments.Add(newComment);

        CommentEntry.Text = string.Empty;
    }
}