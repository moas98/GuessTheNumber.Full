using GuessTheNumber.Multiplayer.ViewModels;

namespace GuessTheNumber.Multiplayer.Views;

public partial class CreateSessionPage : ContentPage
{
    public CreateSessionPage(CreateSessionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
