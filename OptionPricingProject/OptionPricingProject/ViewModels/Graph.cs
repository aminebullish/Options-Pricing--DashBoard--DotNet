using System;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows;
using LiveCharts;
using LiveCharts.Wpf;
using Microsoft.Practices.Prism.Mvvm;
using PricingLibrary.FinancialProducts;
using System.Collections.Generic;
using OptionPricing;

namespace OptionPricingProject
{
    public class Graph : BindableBase
    {
        public GraphData graphData { get; set; }
        public Graph(DateTime startDate, int rebalanceFrequency, int estimationNumber, Market market = null, IOption option = null)
        {
            if (option != null && market != null)
                graphData = new GraphData(option, rebalanceFrequency, startDate, market, estimationNumber);
        }

        public void CreateSeries()
        {
            var dates = graphData.GetDates().ToArray();
            var prices = graphData.GetPrices();
            var optionPrices = graphData?.GetOptionPrices();
            var optionChart = new ChartValues<double>();
            var values = new ChartValues<double>();
            foreach (var optionPrice in optionPrices)
            {
                optionChart.Add(optionPrice);
            }

            foreach (var price in prices)
            {
                values.Add(price);
            }
            var collection = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "PortfolioValues",
                    Values = values
                },
                new LineSeries
                {
                    Title = "OptionPrices",
                    Values = optionChart
                },
            };

            Labels = dates;
            YFormatter = value => value.ToString("C");
            SeriesCollection = collection;
        }

        public void RemoveSeries()
        {
            SeriesCollection = null;
        }

        private SeriesCollection _serie;
        public SeriesCollection SeriesCollection
        {
            get
            {
                return _serie;
            }
            set
            {
                SetProperty(ref _serie, value);
            }
        }
        public string[] Labels { get; set; }
        public Func<double, string> YFormatter { get; set; }

    }
}