using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OptionPricingProject;
using PricingLibrary.Computations;
using PricingLibrary.FinancialProducts;
using OptionPricing.DataSimulation;
using PricingLibrary.Utilities.MarketDataFeed;
using OptionPricing;

namespace OptionPricingProject
{
    public class GraphData
    {
        public DateTime date;
        public Portfolio portfolio;
        public List<DataFeed> ListDataFeed;
        public IOption Option;

        public GraphData(IOption option, int rebalanceFrequency, DateTime startDate, Market market, int estimationNumber)
        {
            Option = option;
            date = startDate;
            switch (Option.UnderlyingShareIds.Length)
            {
                case 1:
                    portfolio = new VanillaPortfolio((VanillaCall)option, market);
                    break;
                default:
                    portfolio = new BasketPortfolio((BasketOption)option, market);
                    break;
            }
            portfolio.RebalancePortfolio(date, rebalanceFrequency, estimationNumber);
        }

        public List<string> GetDates()
        {
            List<string> dates = new List<string>();
            foreach (DateTime date in portfolio.PortfolioValues.Keys)
            {
                dates.Add(date.ToString("yyyy/MM/dd"));
            }
            return dates;
        }

        public List<double> GetOptionPrices()
        {
            List<double> optionPrices = new List<double>();
            foreach (var optionPrice in portfolio.OptionPrices.Values)
            {
                optionPrices.Add(optionPrice);
            }
            return optionPrices;
        }

        public List<double> GetPrices()
        {
            List<double> prices = new List<double>();
            foreach (double price in portfolio.PortfolioValues.Values)
            {
                prices.Add(price);
            }
            return prices;
        }
    }
}
