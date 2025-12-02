using GuessTheNumber.Multiplayer.ViewModels;

namespace GuessTheNumber.Multiplayer.Views;

public partial class MultiplayerMenuPage : ContentPage
{
    public MultiplayerMenuPage(MultiplayerMenuViewModel viewModel)
    {
        try
        {
            InitializeComponent();
            
            if (viewModel == null)
            {
                System.Diagnostics.Debug.WriteLine("ERROR: MultiplayerMenuViewModel is null!");
                return;
            }
            
            BindingContext = viewModel;
            System.Diagnostics.Debug.WriteLine("MultiplayerMenuPage initialized successfully");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"ERROR initializing MultiplayerMenuPage: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }

    protected override void OnAppearing()
    {
        try
        {
            base.OnAppearing();
            System.Diagnostics.Debug.WriteLine("MultiplayerMenuPage appeared");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"ERROR in OnAppearing: {ex.Message}");
        }
    }
}
