using System.Collections.ObjectModel;

namespace SampleAppV2;

public partial class SocialFeedPage : ContentPage
{
    public static SocialFeedPage Instance;
    public ObservableCollection<SocialFeed> SocialFeeds { get; set; }

    public SocialFeedPage()
    {
        InitializeComponent();
        SocialFeeds = new ObservableCollection<SocialFeed>();
        BindingContext = this;
        Instance = this;
    }

    // ── Runs every time the page appears (including after modal closes) ──
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Load all saved posts from SQLite
        var postsFromDb = await DatabaseService.Instance.GetAllPostsAsync();

        // Refresh the collection so the feed always shows latest data
        SocialFeeds.Clear();
        foreach (var post in postsFromDb)
        {
            SocialFeeds.Add(post);
        }
    }

    private async void OnCreatePostClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CreatePostModal));
    }

    private async void OnPostTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is SocialFeed selectedPost)
        {
            // Block private posts
            if (!selectedPost.IsPublic)
            {
                await DisplayAlert("Private Post", "You cannot view this post.", "OK");
                return;
            }

            PostDetailModal.SelectedPost = selectedPost;
            await Shell.Current.GoToAsync(nameof(PostDetailModal));
        }
    }
}