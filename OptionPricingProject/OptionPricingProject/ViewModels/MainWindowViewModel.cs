using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using System.Windows.Controls;
using Microsoft.Practices.Prism.Commands;
using Microsoft.Practices.Prism.Mvvm;
using System.Collections.ObjectModel;
using LiveCharts;
using OptionPricing;
using PricingLibrary.FinancialProducts;
using OptionPricing.DataSimulation;

namespace OptionPricingProject
{
    class MainWindowViewModel : BindableBase
    {
        private WeightsWindow weightsWindow;
        private HistoricalSharesWindow historicaShareslWindow;
        private bool testLaunched;
        private bool basketSelected;
        private Graph _displayGraph;
        private double _strike;
        private DateTime _maturity;
        private DateTime _startDate;
        private string _trackingError;
        private string _payOff;
        private string _selectedOptionType;
        private string _selectedDataType;
        private IOption _selectedOption;
        private int _numberOfShares;
        private string _optionName;
        private int _rebalanceFrequency;
        private int _estimationNumber;
        public Dictionary<IOption, string> OptionMarketType;

        public DelegateCommand LaunchTest { get; private set; }
        public DelegateCommand StopTest { get; private set; }
        public DelegateCommand ChooseShares { get; private set; }
        public DelegateCommand CreateNewOption { get; private set; }
        public DelegateCommand LaunchSelectedOption { get; private set; }
        public DelegateCommand RemoveSelectedOption { get; private set; }
        public ObservableCollection<string> FinancialProducts { get; private set; }
        public ObservableCollection<IOption> AvailableOptions { get; private set; }

        public ObservableCollection<string> DataTypes { get; private set; }

        public string SelectedOptionType
        {
            get { return _selectedOptionType; }
            set
            {
                SetProperty(ref _selectedOptionType, value);
            }
        }

        public IOption SelectedOption
        {
            get { return _selectedOption; }
            set
            {
                SetProperty(ref _selectedOption, value);
                LaunchSelectedOption.RaiseCanExecuteChanged();
                RemoveSelectedOption.RaiseCanExecuteChanged();
            }
        }

        public string SelectedDataType
        {
            get { return _selectedDataType; }
            set
            {
                SetProperty(ref _selectedDataType, value);
            }
        }

        public Graph DisplayGraph
        {
            get
            {
                return _displayGraph;
            }
            set
            {
                SetProperty(ref _displayGraph, value);
            }
        }

        public string OptionName
        {
            get
            {
                return _optionName;
            }
            set
            {
                SetProperty(ref _optionName, value);
            }
        }

        public double Strike
        {
            get
            {
                return _strike;
            }
            set
            {
                SetProperty(ref _strike, value);
                LaunchTest.RaiseCanExecuteChanged();
                CreateNewOption.RaiseCanExecuteChanged();
            }
        }

        public int RebalanceFrequency
        {
            get
            {
                return _rebalanceFrequency;
            }
            set
            {
                SetProperty(ref _rebalanceFrequency, value);
                LaunchTest.RaiseCanExecuteChanged();
                CreateNewOption.RaiseCanExecuteChanged();
                LaunchSelectedOption.RaiseCanExecuteChanged();
            }
        }

        public int EstimationNumber
        {
            get
            {
                return _estimationNumber;
            }
            set
            {
                SetProperty(ref _estimationNumber, value);
                LaunchTest.RaiseCanExecuteChanged();
                CreateNewOption.RaiseCanExecuteChanged();
            }
        }

        public DateTime Maturity
        {
            get
            {
                return _maturity;
            }
            set
            {
                SetProperty(ref _maturity, value);
                LaunchTest.RaiseCanExecuteChanged();
                LaunchSelectedOption.RaiseCanExecuteChanged();
            }
        }

        public DateTime StartDate
        {
            get
            {
                return _startDate;
            }
            set
            {
                SetProperty(ref _startDate, value);
                LaunchTest.RaiseCanExecuteChanged();
                LaunchSelectedOption.RaiseCanExecuteChanged();
            }
        }

        public int NumberOfShares
        {
            get
            {
                return _numberOfShares;
            }
            set
            {
                SetProperty(ref _numberOfShares, value);
                LaunchTest.RaiseCanExecuteChanged();
                CreateNewOption.RaiseCanExecuteChanged();
            }
        }

        public string TrackingError
        {
            get
            {
                return _trackingError;
            }
            set
            {
                SetProperty(ref _trackingError, value);
            }
        }

        public string PayOff
        {
            get
            {
                return _payOff;
            }
            set
            {
                SetProperty(ref _payOff, value);
            }
        }

        public MainWindowViewModel()
        {
            // var data = GetBase.getDataFeed();
            FinancialProducts = new ObservableCollection<string>();
            AvailableOptions = new ObservableCollection<IOption>();
            DataTypes = new ObservableCollection<string>();
            DataTypes.Add("Simulated Data");
            DataTypes.Add("Historical Data");
            FinancialProducts.Add("Vanilla");
            FinancialProducts.Add("Basket");
            OptionMarketType = new Dictionary<IOption, string>();
            DisplayGraph = new Graph(DateTime.Today, RebalanceFrequency, 0);
            testLaunched = false;
            basketSelected = false;
            LaunchTest = new DelegateCommand(start, canLaunchTest);
            StopTest = new DelegateCommand(stop, canStopTest);
            ChooseShares = new DelegateCommand(getWeights, canGetWeights);
            CreateNewOption = new DelegateCommand(createOption, canCreateOption);
            LaunchSelectedOption = new DelegateCommand(startSelectedOption, canLaunchSelectedOption);
            RemoveSelectedOption = new DelegateCommand(removeSelectedOption, canRemoveSelectedOption);
            Maturity = DateTime.Today;
            StartDate = DateTime.Today;
        }

        public BasketOption CreateBasketOption()
        {
            if (SelectedDataType.Equals("Simulated Data"))
            {
                var shares = new Share[NumberOfShares];
                var weightwindowViewModel = (WeightViewModel)weightsWindow.DataContext;
                var SharesNames = weightwindowViewModel.NameList;
                for (int i = 0; i < NumberOfShares; i++)
                {
                    shares[i] = new Share(SharesNames[i], i.ToString());
                }
                return new BasketOption(OptionName, shares, weightwindowViewModel.weights.ToArray(), Maturity, Strike);
            }
            else
            {
                var historicalViewModel = (HistoricalSharesViewModel)historicaShareslWindow.DataContext;
                var shares = historicalViewModel.ShareList.ToArray();
                var weights = historicalViewModel.WeightsList.ToArray();
                return new BasketOption(OptionName, shares, weights, Maturity, Strike);
            }
        }

        private bool canLaunchTest()
        {
            return !TestLaunched && AllParametersAreValid() && DateTime.Compare(Maturity, StartDate) > 0;
        }

        private bool canLaunchSelectedOption()
        {
            return SelectedOption != null && RebalanceFrequency > 0 && DateTime.Compare(Maturity, StartDate) > 0;
        }

        private bool canStopTest()
        {
            return TestLaunched;
        }

        private bool canRemoveSelectedOption()
        {
            return SelectedOption != null;
        }

        private bool canGetWeights()
        {
            return true;
        }

        private bool canCreateOption()
        {
            return Strike > 0 && NumberOfShares > 0;
        }

        private void start()
        {
            IOption option;
            switch (SelectedOptionType)
            {
                case "Vanilla":
                    option = new VanillaCall(OptionName, OptionConst.firstShare, Maturity, Strike);
                    break;
                default:
                    option = CreateBasketOption();
                    break;
            }
            Market market;
            switch (SelectedDataType)
            {
                case "Simulated Data":
                    market = new MarketSimulation(option, StartDate);
                    break;
                default:
                    market = new MarketFromBase(StartDate, option);
                    break;
            }

            DisplayGraph = new Graph(StartDate, RebalanceFrequency, EstimationNumber, market, option);
            DisplayGraph.CreateSeries();
            TrackingError = DisplayGraph.graphData.portfolio.getTrackingError().ToString();
            PayOff = DisplayGraph.graphData.portfolio.getPayOff().ToString();
            TestLaunched = true;
        }

        private void startSelectedOption()
        {
            Market market;
            string marketType;
            OptionMarketType.TryGetValue(SelectedOption, out marketType);
            switch (marketType)
            {
                case "Simulated Data":
                    market = new MarketSimulation(SelectedOption, StartDate);
                    break;
                default:
                    market = new MarketFromBase(StartDate, SelectedOption);
                    break;
            }
            DisplayGraph = new Graph(StartDate, RebalanceFrequency, EstimationNumber, market, SelectedOption);
            DisplayGraph.CreateSeries();
            TrackingError = DisplayGraph.graphData.portfolio.getTrackingError().ToString();
            PayOff = DisplayGraph.graphData.portfolio.getPayOff().ToString();
        }

        private void removeSelectedOption()
        {
            AvailableOptions.Remove(SelectedOption);
        }

        private void stop()
        {
            DisplayGraph.RemoveSeries();
            TestLaunched = false;
        }

        private void createOption()
        {
            IOption option;
            switch (SelectedOptionType)
            {
                case "Vanilla":
                    option = new VanillaCall(OptionName, OptionConst.firstShare, Maturity, Strike);
                    break;
                default:
                    option = CreateBasketOption();
                    break;
            }
            Market market;
            switch (SelectedDataType)
            {
                case "Simulated Data":
                    market = new MarketSimulation(option, StartDate);
                    break;
                default:
                    market = new MarketFromBase(StartDate, option);
                    break;
            }
            OptionMarketType.Add(option, SelectedDataType);
            AvailableOptions.Add(option);
        }

        private void getWeights()
        {
            if (SelectedDataType.Equals("Simulated Data"))
            {
                weightsWindow = new WeightsWindow(NumberOfShares);
                weightsWindow.Show();
            }
            else
            {
                historicaShareslWindow = new HistoricalSharesWindow(NumberOfShares);
                historicaShareslWindow.Show();
            }
        }


        public bool TestLaunched
        {
            get { return testLaunched; }
            set
            {
                SetProperty(ref testLaunched, value);
                LaunchTest.RaiseCanExecuteChanged();
                StopTest.RaiseCanExecuteChanged();
            }
        }


        public bool AllParametersAreValid()
        {
            return Strike > 0 && EstimationNumber > 0 && NumberOfShares > 0 && RebalanceFrequency > 0;
        }

    }
}