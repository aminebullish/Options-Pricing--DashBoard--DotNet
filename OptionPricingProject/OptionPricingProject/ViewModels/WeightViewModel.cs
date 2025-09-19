using Microsoft.Practices.Prism.Commands;
using Microsoft.Practices.Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptionPricingProject
{
    public class WeightViewModel : BindableBase
    {
        private int NumberOfShares;
        private bool _validWeight;
        private double _currentWeight;
        private string _shareName;
        private WeightsWindow Window;
        public List<double> weights { get; set; }
        public DelegateCommand SubmitWeight { get; private set; }
        public DelegateCommand Finish { get; private set; }
        public ObservableCollection<string> WeightsList { get; set; }
        public ObservableCollection<string> NameList { get; set; }
        public bool Close { get; set; }

        public WeightViewModel(int numberOfShares, WeightsWindow window)
        {
            _validWeight = false;
            weights = new List<double>();
            WeightsList = new ObservableCollection<string>();
            NameList = new ObservableCollection<string>();
            SubmitWeight = new DelegateCommand(addShare, isValidWeight);
            Finish = new DelegateCommand(closeWindow, done);
            NumberOfShares = numberOfShares;
            Window = window;
        }

        public string ShareName
        {
            get { return _shareName; }
            set
            {
                SetProperty(ref _shareName, value);
            }
        }
        private bool done()
        {
            return ValidWeight;
        }


        private bool isValidWeight()
        {
            return true;
        }
        public double CurrentWeight
        {
            get { return _currentWeight; }
            set
            {
                SetProperty(ref _currentWeight, value);
            }
        }

        private void addShare()
        {
            weights.Add(CurrentWeight);
            WeightsList.Add(CurrentWeight.ToString());
            NameList.Add(ShareName);
            ValidWeight = NumberOfShares == WeightsList.Count;
        }

        private void closeWindow()
        {
            Window.Close();
        }

        private bool ValidWeight
        {
            get { return _validWeight; }
            set
            {
                SetProperty(ref _validWeight, value);
                Finish.RaiseCanExecuteChanged();
            }
        }
    }
}
