using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PricingLibrary.Utilities.MarketDataFeed;
using PricingLibrary.FinancialProducts;

namespace OptionPricingProject.DataSimulation
{
    public class MarketSimulation
    {
        public IOption SeedOption { get; private set; }
        public DateTime DebutDate { get; private set; }

        public MarketSimulation(IOption seedOption, DateTime debutDate)
        {
            SeedOption = seedOption;
            DebutDate = debutDate;
        }
        public List<DataFeed> getMarketSimulation()
        {
            var dataProvider = new SimulatedDataFeedProvider();
            return dataProvider.GetDataFeed(SeedOption, DebutDate);
        }

        public decimal getSpot(DateTime date, string id)
        {
            var listDataFeed = this.getMarketSimulation();
            decimal spot;
            listDataFeed.Select(data => data).Where(d => d.Date.Equals(date)).ToList().FirstOrDefault().PriceList.TryGetValue(id, out spot);
            return spot;
        }
    }
}
