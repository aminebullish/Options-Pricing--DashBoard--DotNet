using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PricingLibrary.FinancialProducts;
using PricingLibrary.Utilities.MarketDataFeed;
using PricingLibrary.Computations;
using OptionPricing.DataSimulation;

namespace OptionPricing
{
    /// <summary>
    /// Class to rebalance and retrieve the tracking error of the portfolio containing a BasketOption
    /// </summary>
    class BasketPortfolio : Portfolio
    {
        /// <summary>
        /// Constructor of a portfolio containing a BasketOption
        /// </summary>
        /// <param name="option"> The basketOption</param>
        /// <param name="market"> The market in which the portfolio is valued</param>
        public BasketPortfolio(BasketOption option, Market market)
        {
            Option = option;
            Market = market;
            PortfolioValues = new Dictionary<DateTime, double>();
            OptionPrices = new Dictionary<DateTime, double>();
        }

        /// <summary>
        /// Procedure that rebalances the portfolio containing a BasketOption
        /// </summary>
        /// <param name="dateDebut"> Starting date of the rebalancing</param>
        /// <param name="frequency"> Rebalancing frequency</param>
        /// <param name="fenetre"> Estimation window of the parameters</param>
        public override void RebalancePortfolio(DateTime dateDebut, int frequency, int fenetre)
        {
            var dateCourante = dateDebut;
            var basketOption = (BasketOption) Option;
            var shareIds = basketOption.UnderlyingShareIds;
            var spots = new double[shareIds.Length];

            for (int i = 0; i < shareIds.Length; i++)
            {
                spots[i] = (double) Market.getSpot(dateCourante, shareIds[i]);
            }

            var volatilities = Market.GenerateVolatilityVector(fenetre);
            var correlation = Market.GeneratecorrelationMatrix(fenetre);

            // The pricer is called at the start date to affect composition of the portfolio
            var pricer = new Pricer();
            var prixDelta = pricer.PriceBasket(basketOption, dateCourante, 365, spots, volatilities,correlation);
            var portefeuille = new BasketPortfolioComposition(prixDelta.Deltas, prixDelta.Price - multTab(spots, prixDelta.Deltas), dateCourante);


            // The portfolio value and the theoretical value of the option are added to the relevant dictionariesPortfolioValues.Add(dateCourante, prixDelta.Price);
            OptionPrices.Add(dateCourante, prixDelta.Price);

            // The first value of the market is removed because otherwise the foreach loop will start with the start date
            Market.ListeMarket.RemoveAt(0);

            // n will serve as a counter to know when to rebalance
            // ( It is also possible to initialize n at 0 )
            int n = 1;

            foreach (DataFeed data in Market.ListeMarket)
            {
                dateCourante = data.Date;
                for (int i = 0; i < spots.Length; i++)
                {
                    spots[i] = (double) Market.getSpot(dateCourante, shareIds[i]);
                }
                var value = portefeuille.GetPortfolioValue(spots,dateCourante);
                PortfolioValues.Add(dateCourante, value);
                prixDelta = pricer.PriceBasket(basketOption, dateCourante, 365, spots, volatilities, correlation );
                OptionPrices.Add(dateCourante, prixDelta.Price);

                // We rebalance every f days, with f representing the frequency
                if (n % frequency == 0)
                {
                    portefeuille.RiskedPartArray = prixDelta.Deltas;
                    portefeuille.FreeRiskedPart = value - multTab(spots, prixDelta.Deltas);
                }
                n++;
            }
        }

        /// <summary>
        /// Function that computes the scalar product of two arrays
        /// </summary>
        /// <param name="tab1">First array</param>
        /// <param name="tab2">Second array</param>
        /// <returns> The scalar product</returns>
        public double multTab(double[] tab1, double[] tab2)
        {
            if ( tab1.Length != tab2.Length)
            {
                throw new Exception("The arrays must have same length");
            }
            var result = 0.0;

            for (int i = 0; i < tab1.Length; i++)
            {
                result = result + tab1[i] * tab2[i];
            }

            return result;
        }
   
    }
}

