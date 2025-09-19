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
    /// Class to rebalance and retrieve the tracking error of the portfolio containing a VanillaCall
    /// </summary>
    class VanillaPortfolio : Portfolio
     
    {
        /// <summary>
        /// Constructor of a portfolio containing a VanillaCall
        /// </summary>
        /// <param name="option"></param>
        /// <param name="market"></param>
        public VanillaPortfolio(VanillaCall option, Market market)
        {
            Option = option;
            Market = market;
            PortfolioValues = new Dictionary<DateTime, double>();
            OptionPrices = new Dictionary<DateTime, double>();
        }

        /// <summary>
        /// Procedure that rebalances the portfolio containing a VanillaCall
        /// </summary>
        /// <param name="dateDebut"> Starting date of the rebalancing</param>
        /// <param name="frequency"> Rebalancing frequency</param>
        /// <param name="fenetre"> Estimation window of the parameters</param>
        public override void RebalancePortfolio(DateTime dateDebut, int frequency, int fenetre)
        {
            
            var dateCourante = dateDebut;
            var vanillaCall = (VanillaCall) Option;
            var shareId = vanillaCall.UnderlyingShareIds[0];
            var spot = (double) Market.getSpot(dateCourante, shareId);
            var pricer = new Pricer();
            var volatility = Market.GenerateVolatilityVector(fenetre)[0];
            
            // The pricer is called at the start date to affect the composition of the portfolio
            var prixDelta = pricer.PriceCall(vanillaCall, dateCourante, 365, spot, volatility);
            var portefeuille = new VanillaPortfolioComposition(prixDelta.Deltas[0], prixDelta.Price - spot * prixDelta.Deltas[0], dateCourante);

            // The portfolio value and the theoretical value of the option are added to the relevant dictionaries
            PortfolioValues.Add(dateCourante, prixDelta.Price);
            OptionPrices.Add(dateCourante, prixDelta.Price);

            // The first value of the market is removed because otherwise the foreach loop will start with the start date
            var market = Market;
            market.ListeMarket.RemoveAt(0);

            // n will serve as a counter to know when to rebalance
            // ( It is also possible to initialize n at 0 )
            int n = 1;

            foreach (DataFeed data in Market.ListeMarket)
            {
                dateCourante = data.Date;
                spot = (double) market.getSpot(dateCourante, shareId);
                var spotTable = new double[1];
                spotTable[0] = spot;
                var value = portefeuille.GetPortfolioValue(spotTable,dateCourante);
                PortfolioValues.Add(dateCourante, value);
                prixDelta = pricer.PriceCall(vanillaCall, dateCourante, 365, spot, volatility);
                OptionPrices.Add(dateCourante, prixDelta.Price);

                // We rebalance every f days, with f representing the frequency
                if (n % frequency == 0)
                {
                    portefeuille.RiskedPart = prixDelta.Deltas[0];
                    portefeuille.FreeRiskedPart = value - prixDelta.Deltas[0] * spot;
                }
                n++;
            }
        }

      
    
    }
}
