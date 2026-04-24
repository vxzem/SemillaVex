namespace SampleAppV2;

public partial class DetailPage : ContentPage
{
	public DetailPage(Item item)
	{
		InitializeComponent();
		BindingContext = item;
	}
}