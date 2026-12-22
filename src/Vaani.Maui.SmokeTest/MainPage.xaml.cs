namespace Vaani.Maui.SmokeTest;
public partial class MainPage : ContentPage
{
    private int _count;
    public MainPage() { InitializeComponent(); }
    private void OnCounterClicked(object? sender, EventArgs e)
    {
        _count++;
        CounterButton.Text = $"Tap count: {_count}";
    }
}
