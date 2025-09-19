using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PricingLibrary.Utilities.MarketDataFeed;
using PricingLibrary.FinancialProducts;
using System.Runtime.InteropServices;

namespace OptionPricing.DataSimulation
{
    public class MarketSimulation : Market
    {
        /// <summary>
        ///  The constructor of the simulated market data
        /// </summary>
        /// <param name="seedOption"> the option covered</param>
        /// <param name="debutDate">the first calculation date</param>
        public MarketSimulation(IOption seedOption, DateTime debutDate)
        {
            SeedOption = seedOption;
            startDate = debutDate;
            var dataProvider = new SimulatedDataFeedProvider();
            ListeMarket = dataProvider.GetDataFeed(SeedOption, startDate);
            dictioMarket = getDictioMarket();
        }

        /// <summary>
        /// function that returns the price of an asset at a given date
        /// </summary>
        /// <param name="date">the date: Datetime Object</param>
        /// <param name="id"> the asset Id: String </param>
        /// <returns></returns>
        public override decimal getSpot(DateTime date, string id)
        {
            decimal spot;
            ListeMarket.Select(data => data).Where(d => d.Date.Equals(date)).ToList().FirstOrDefault().PriceList.TryGetValue(id, out spot);
            return spot;
        }

        

    }
}
