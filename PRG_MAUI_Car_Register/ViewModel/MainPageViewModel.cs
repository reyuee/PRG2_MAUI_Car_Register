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
            get {return searchResult; }

            set
            {
                searchResult = value;

                if (PropertyChanged != null)
                {

                    PropertyChanged(this, new PropertyChangedEventArgs("SearchResult"));


                }

            }

        }


    }


}
