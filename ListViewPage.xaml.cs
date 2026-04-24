using System.Collections.ObjectModel;

namespace SampleAppV2;

public partial class ListViewPage : ContentPage
{
    public ObservableCollection<Item> Items { get; set; }

    public ListViewPage()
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

        BindingContext = this;
    }

    private async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is Item item)
        {
            await DisplayAlert("Selected", item.Name, "OK");
        }
    }
}