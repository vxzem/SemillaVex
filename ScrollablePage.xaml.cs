using System.Collections.ObjectModel;

namespace SampleAppV2;

public partial class ScrollablePage : ContentPage
{
    public ObservableCollection<Item> Items { get; set; }

    public ScrollablePage()
    {
        InitializeComponent();

        Items = new ObservableCollection<Item>
        {
            new Item { Name = "Item 1", Description = "Description 1" },
            new Item { Name = "Item 2", Description = "Description 2" },
            new Item { Name = "Item 3", Description = "Description 3" },
            new Item { Name = "Item 4", Description = "Description 4" },
            new Item { Name = "Item 5", Description = "Description 5" }
        };

        // Dynamically add UI
        foreach (var item in Items)
        {
            var frame = new Border
            {
                Padding = 10,
                Margin = 5,
                Content = new VerticalStackLayout
                {
                    Children =
                    {
                        new Label { Text = item.Name, FontAttributes = FontAttributes.Bold },
                        new Label { Text = item.Description }
                    }
                }
            };

            ((VerticalStackLayout)((ScrollView)Content).Content).Children.Add(frame);
        }
    }
}