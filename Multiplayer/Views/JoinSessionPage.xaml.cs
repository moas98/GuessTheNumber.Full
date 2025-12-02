using GuessTheNumber.Multiplayer.ViewModels;

namespace GuessTheNumber.Multiplayer.Views;

public partial class JoinSessionPage : ContentPage
{
    public JoinSessionPage(JoinSessionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
