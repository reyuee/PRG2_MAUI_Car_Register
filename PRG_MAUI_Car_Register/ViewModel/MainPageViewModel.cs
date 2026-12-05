using PRG_MAUI_Car_Register.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Linq;

using System.Windows.Input;

namespace PRG_MAUI_Car_Register.ViewModel
{
    public class MainPageViewModel : INotifyPropertyChanged

    {
        public event PropertyChangedEventHandler PropertyChanged;

        private string searchResult = "Sökresultat visas här: ";
        public string SearchResult

        {
            get { return searchResult; }

            set
            {
                searchResult = value;

                if (PropertyChanged != null)
                {

                    PropertyChanged(this, new PropertyChangedEventArgs("SearchResult"));


                }
            }
        }

        private string registrationNumber = "";

        public string RegistrationNumber
        {
            get { return registrationNumber; }

            set
            {
                registrationNumber = value;

                if (PropertyChanged != null)
                {


                    PropertyChanged(this, new PropertyChangedEventArgs("RegistrationNumber"));

                }


            }

        }

        private string manufacturer = "";
        public string Manufacturer
        {
            get { return manufacturer; }

            set
            {
                manufacturer = value;
                if (PropertyChanged != null)
                {


                    PropertyChanged(this, new PropertyChangedEventArgs("Manufacturer"));

                }


            }


        }

        private string searchRegistrationNumber = "";
        public string SearchRegistrationNumber
        {
            get { return searchRegistrationNumber; }
            set
            {
                searchRegistrationNumber = value;
                if (PropertyChanged != null)

                {
                    PropertyChanged(this, new PropertyChangedEventArgs("SearchRegistrationNumber"));

                }
            }

        }

        private int selectedTypeIndex = 0;

        public int SelectedTypeIndex
        {
            get { return selectedTypeIndex; }
            set
            {
                selectedTypeIndex = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("SelectedTypeIndex"));

                }
            }
        }

        private string model = "";
        public string Model
        {
            get { return model; }
            set
            {
                model = value;
                if (PropertyChanged != null)

                {
                    PropertyChanged(this, new PropertyChangedEventArgs("Model"));

                }
            }
        }

        private string yearModel = "";
        public string YearModel
        {
            get { return yearModel; }
            set
            {

                yearModel = value;
                if (PropertyChanged != null)
                {

                    PropertyChanged(this, new PropertyChangedEventArgs("YearModel"));

                }
            }



        }

        private ObservableCollection<Vehicle> vehicleList = new ObservableCollection<Vehicle>();

        private IEnumerable<Vehicle> filteredVehicles;
        public IEnumerable<Vehicle> FilteredVehicles
        {
            get { return filteredVehicles; }
            set
            {
                filteredVehicles = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("FilteredVehicles"));
                }
            }
        }

        private ICommand registerCommand;
        public ICommand RegisterCommand
        {
            get { return registerCommand; }


        }

        private ICommand searchCommand;
        public ICommand SearchCommand
        {
            get { return searchCommand; }
        }
        public MainPageViewModel()
        {


            filteredVehicles = vehicleList;

            registerCommand = new Command(RegisterVehicle);
            searchCommand = new Command(SearchVehicle);

        }

        public async void RegisterVehicle()
        {
            try
            {
                Vehicle vehicle;

                if (SelectedTypeIndex == 0)
                {
                    vehicle = new Car();
                }
                else if (SelectedTypeIndex == 1)
                {
                    vehicle = new MC();
                }
                else
                {
                    vehicle = new Truck();
                }

                vehicle.RegistrationNumber = RegistrationNumber;
                vehicle.Manufacturer = Manufacturer;
                vehicle.Model = Model;

                int parsedYear = 0;
                if (int.TryParse(YearModel, out parsedYear) == false)
                {
                    await Shell.Current.DisplayAlert("Fel", "Skriv en giltig årsmodell med siffror.", "Okej");
                    return;
                }
                vehicle.YearModel = parsedYear;

                vehicleList.Add(vehicle);
                FilteredVehicles = vehicleList;

                ClearTextFields();
            }
            catch (ArgumentException ex)
            {
                await Shell.Current.DisplayAlert("Fel", ex.Message, "Okej");
            }
        }

        private string selectedCategory = "Alla";
        public string SelectedCategory
        {
            get { return selectedCategory; }
            set
            {
                selectedCategory = value;
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs("SelectedCategory"));
                }
                FilterVehicles(selectedCategory);
            }
        }

        public void FilterVehicles(string category)
        {
            if (category == "Alla")
            {
                FilteredVehicles = vehicleList;
            }
            else if (category == "Bil")
            {
                FilteredVehicles = vehicleList.OfType<Car>().ToList();
            }
            else if (category == "MC")
            {
                FilteredVehicles = vehicleList.OfType<MC>().ToList();
            }
            else if (category == "Lastbil")
            {
                FilteredVehicles = vehicleList.OfType<Truck>().ToList();
            }
        }

        public void SearchVehicle()
        {
            if (string.IsNullOrWhiteSpace(SearchRegistrationNumber))
            {
                SearchResult = "Skriv ett registreringsnummer för att söka";
                return;
            }

            string searchTerm = SearchRegistrationNumber.Trim().ToUpper();

            Vehicle foundVehicle = null;

            foreach (Vehicle v in vehicleList)
            {
                if (v.RegistrationNumber != null && v.RegistrationNumber.ToUpper() == searchTerm)
                {
                    foundVehicle = v;
                    break;
                }
            }

            if (foundVehicle != null)
            {
                SearchResult = foundVehicle.GetDescription();
            }
            else
            {
                SearchResult = "Inget fordon hittades.";
            }
        }

        private void ClearTextFields()
        {

            RegistrationNumber = "";

            Manufacturer = "";
            Model = "";
            YearModel = "";

        }

    }

}