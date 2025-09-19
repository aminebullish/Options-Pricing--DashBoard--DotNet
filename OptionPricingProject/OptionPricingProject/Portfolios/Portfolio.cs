using PricingLibrary.FinancialProducts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PricingLibrary.Utilities.MarketDataFeed;
using PricingLibrary.Computations;
using OptionPricing.DataSimulation;

namespace OptionPricing
{
    /// <summary>
    /// Super class to rebalance and retrieve the tracking error of the portfolio
    /// </summary>
    public abstract class Portfolio
    {
        /// <summary>
        /// Portfolio's option
        /// </summary>
        public IOption Option;

        /// <summary>
        /// Market in which the portfolio is valued
        /// </summary>
        public Market Market;

        /// <summary>
        /// Dictionary containing the value of the portfolio on each date from the start date to the maturity of the option
        /// </summary>
        public Dictionary<DateTime, double> PortfolioValues;

        /// <summary>
        /// Dictionary containing the theoretical price of the option on each date from the start date to the maturity of the option
        /// </summary>
        public Dictionary<DateTime, double> OptionPrices;

        /// <summary>
        /// Procedure that rebalances the portfolio
        /// </summary>
        /// <param name="dateDebut"> Starting date of the rebalancing</param>
        /// <param name="frequency"> Rebalancing frequency</param>
        /// <param name="fenetre"> Estimation window of the parameters</param>
        abstract public void RebalancePortfolio(DateTime dateDebut, int frequency, int fenetre);

        /// <summary>
        /// Function that computes the tracking error of the portfolio
        /// </summary>
        /// <returns>The tracking error of the portfolio</returns>
        public double getTrackingError()
        {   
            var priceList = Market.ListeMarket.Where(d => d.Date.Equals(Option.Maturity)).Select(d => d.PriceList).First();
            return Option.GetPayoff(priceList) - PortfolioValues.Last().Value;
        }

        /// <summary>
        /// Function that computes the payoff of the option
        /// </summary>
        /// <returns>The payoff of the option</returns>
        public double getPayOff()
        {
            var priceList = Market.ListeMarket.Where(d => d.Date.Equals(Option.Maturity)).Select(d => d.PriceList).First();
            return Option.GetPayoff(priceList);
        }
    }
}
