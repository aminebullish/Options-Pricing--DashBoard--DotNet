using Microsoft.Practices.Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OptionPricing;
using Microsoft.Practices.Prism.Commands;
using PricingLibrary.FinancialProducts;

namespace OptionPricingProject
{
    class HistoricalSharesViewModel : BindableBase
    {
        private string _selectedId;
        private double _weight;
        public ObservableCollection<string> ShareIds { get; private set; }
        public ObservableCollection<string> ChosenIds { get; private set; }
        public ObservableCollection<double> WeightsList { get; private set; }
        public List<Share> ShareList { get; private set; }
        public DelegateCommand Submit { get; private set; }
        public DelegateCommand Finish { get; private set; }
        private HistoricalSharesWindow Window;
        private int _numberOfShares;
        private bool _finished;

        public HistoricalSharesViewModel(HistoricalSharesWindow window, int numberOfShares)
        {

            List<string> ids = GetBase.getListOfShareIds();
            ShareIds = new ObservableCollection<string>(ids);
            Window = window;
            _numberOfShares = numberOfShares;
            Submit = new DelegateCommand(addShare, canAddShare);
            Finish = new DelegateCommand(closeWindow, done);
            WeightsList = new ObservableCollection<double>();
            ChosenIds = new ObservableCollection<string>();
            ShareList = new List<Share>();

        }

        private bool canAddShare()
        {
            return true;
        }

        private bool done()
        {
            return Finished;
        }

        public string SelectedId
        {
            get { return _selectedId; }
            set
            {
                SetProperty(ref _selectedId, value);
            }
        }

        public double Weight
        {
            get { return _weight; }
            set
            {
                SetProperty(ref _weight, value);
            }
        }

        private void addShare()
        {
            WeightsList.Add(Weight);
            ChosenIds.Add(SelectedId);
            Share chosenShare = GetBase.CreateShare(SelectedId);
            ShareList.Add(chosenShare);
            Finished = _numberOfShares == WeightsList.Count;
        }

        private void closeWindow()
        {
            Window.Close();
        }

        private bool Finished
        {
            get
            {
                return _finished; 
            }
            set
            {
                SetProperty(ref _finished, value);
                Finish.RaiseCanExecuteChanged();
            }
        }
    }
}
