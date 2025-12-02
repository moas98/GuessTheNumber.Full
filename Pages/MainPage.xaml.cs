using GuessTheNumber.Models;
using GuessTheNumber.PageModels;

namespace GuessTheNumber.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}