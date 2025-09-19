using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PricingLibrary.FinancialProducts;
using PricingLibrary.Utilities.MarketDataFeed;
using System.Runtime.InteropServices;

namespace OptionPricing
{
    class MarketFromBase : Market
    {
        /// <summary>
        /// constructor of market from base
        /// </summary>
        /// <param name="theStartDate">the first calculatio date</param>
        /// <param name="option"> the option covered</param>
        public MarketFromBase(DateTime theStartDate, IOption option)
        {
            List<DataFeed> listDataFeed = new List<DataFeed>();
            String[] shareIds = option.UnderlyingShareIds;
            DateTime endDate = option.Maturity;
            DateTime current = theStartDate;
            var req = GetBase.GetDataBase(current, endDate, shareIds);
            var listDates = req.Select(d => d.date).Distinct();

            foreach (var elem in listDates)
            {
                Dictionary<string, decimal> pricelist = new Dictionary<string, decimal>();
                foreach (var cour in shareIds)
                {
                    pricelist.Add(cour, req.Where(d => d.date == elem && d.id == cour).Select(d => d.value).ToList().First());
                }
                listDataFeed.Add(new DataFeed(elem, pricelist));
                
            }
            ListeMarket = listDataFeed;
            startDate = theStartDate;
            SeedOption = option;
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

            return dictioMarket[date].PriceList[id];
        }

    }
}
