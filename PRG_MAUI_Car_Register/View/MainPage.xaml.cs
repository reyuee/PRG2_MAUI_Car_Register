using PRG_MAUI_Car_Register.ViewModel;

namespace PRG_MAUI_Car_Register.View
{
    public partial class MainPage : ContentPage
    {
        private MainPageViewModel viewModel = new MainPageViewModel();

        public MainPage()
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        
    }
}