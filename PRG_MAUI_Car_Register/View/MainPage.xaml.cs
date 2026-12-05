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

        private void OnRegisterClicked(object sender, EventArgs e)
        {
            viewModel.RegisterVehicle();
        }

        private void OnRadioCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            if (e.Value == true)
            {
                if (sender == radioAll)
                {
                    viewModel.FilterVehicles("Alla");
                }
                else if (sender == radioCar)
                {
                    viewModel.FilterVehicles("Bil");
                }
                else if (sender == radioMC)
                {
                    viewModel.FilterVehicles("MC");
                }
                else if (sender == radioTruck)
                {
                    viewModel.FilterVehicles("Lastbil");
                }

            }
        }

        private void OnSearchClicked(object sender, EventArgs e)
        {
            viewModel.SearchVehicle();
        }
    }
}