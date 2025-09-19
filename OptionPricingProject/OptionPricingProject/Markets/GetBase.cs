using PricingLibrary.FinancialProducts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PricingLibrary.Utilities.MarketDataFeed;
using OptionPricingProject.Markets;

namespace OptionPricing
{   /// <summary>
    /// Class responsible of the communication with the base  
    /// </summary>
    public static class GetBase
    {
      
        /// <summary>
        /// Function that returns all market data needed for the calculation of the portfolio and options 
        /// </summary>
        /// <param name="startDate"> The first calculation date</param>
        /// <param name="endDate"> The day we get the final tracking error </param>
        /// <param name="listIds"> List of assets tickers in the base</param>
        /// <returns> Market data</returns>
        static public List<HistoricalShareValues> GetDataBase(DateTime startDate, DateTime endDate, string[] listIds)
        {
            using (var db = new DataClasses1DataContext())
            {
                var req = db.HistoricalShareValues.Where(d => d.date >= startDate && d.date <= endDate).ToList();
                return req;
            }
        }


        /// <summary>
        /// function that give the name corresponding to a and asset Id in the base 
        /// </summary>
        /// <param name="ticker"> asset Id </param>
        /// <returns> name of the ticker</returns>
        static public String getNameFromId(String ticker)
        {
            using (var db = new DataClasses1DataContext())
            {

                var testreq = db.ShareNames.Where(d => d.id == ticker).Select(d => d.name).ToList().ElementAt(0);
                return testreq;
            }

        }

        /// <summary>
        /// Function that returns the tickers of all the assets available in the base 
        /// </summary>
        /// <returns>List of share Ids </returns>
        static public List<String> getListOfShareIds()
        {
            using (var db = new DataClasses1DataContext())
            {
                var testreq = db.ShareNames.Select(d => d.id).ToList();
                return testreq;
            }
        }

        /// <summary>
        /// Function that gives all the date available in the base
        /// </summary>
        /// <returns> List of the date available</returns>
        static public List<DateTime> getListDates()
        {
            using (var db = new DataClasses1DataContext())
            {
                var testreq = db.HistoricalShareValues.Select(d => d.date).Distinct().ToList();
                return testreq;
            }
        }

        /// <summary>
        /// Function creating a Share class from an asset Id 
        /// </summary>
        /// <param name="ticker"> The Id of an asset in the existing in the base</param>
        /// <returns> a Share class</returns>
        static public Share CreateShare(string ticker)
        {
            var share = new Share(getNameFromId(ticker), ticker);
            return share;
        }


    }
}
