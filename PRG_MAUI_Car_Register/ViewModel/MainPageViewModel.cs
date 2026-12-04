using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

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

        private string registrationNumer = " ";

        public string RegistrationNumer
        {
            get { return registrationNumer; }

            set
            {
                registrationNumer = value;

                if (PropertyChanged != null)
                {


                    PropertyChanged(this, new PropertyChangedEventArgs("RegistrationNumber"));

                }


            }

        }

        private string manufacturer = " ";
        public string Manufacturer
        {
            get { return manufacturer; }

            set
            {
                manufacturer = value;
                if (PropertyChanged != null)
                {


                    PropertyChanged(this, new PropertyChangedEventArgs("RegistrationNumber"));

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





    }

}