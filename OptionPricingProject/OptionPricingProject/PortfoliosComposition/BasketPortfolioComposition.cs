using PricingLibrary.Utilities;
using PricingLibrary.Utilities.MarketDataFeed;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptionPricing
{
    /// <summary>
    /// Class that computes the composition of the portfolio containing a BasketOption
    /// </summary>
    public class BasketPortfolioComposition : PortfolioComposition
    {
        /// <summary>
        /// Amount available of the risky assets
        /// </summary>
        public double[] RiskedPartArray { get; set; }

        /// <summary>
        /// Constructor of the composition of a portfolio containing a BasketOption
        /// </summary>
        /// <param name="riskedPart"> Amount of the risk-free asset</param>
        /// <param name="freeRiskedPart"> Amount of the risky asset</param>
        /// <param name="lastEvaluationDate"> Last date of evaluation of the portfolio</param>
        public BasketPortfolioComposition(double[] riskedPartArray, double freeRiskPart, DateTime lastEvaluationDate)
        {
            RiskedPartArray = riskedPartArray;
            FreeRiskedPart = freeRiskPart;
            LastEvaluationDate = lastEvaluationDate;
        }

        /// <summary>
        /// Function that calculates the value of the portfolio containing a BasketOption
        /// </summary>
        /// <param name="spot">Array containing the values of the spots </param>
        /// <param name="evaluationDate"> Date in which we evaluate the portfolio</param>
        /// <returns></returns>
        public override double GetPortfolioValue(double[] spot, DateTime evaluationDate)
        {
            var numberOfDays = DayCount.CountBusinessDays(LastEvaluationDate, evaluationDate);
            var timespan = DayCount.ConvertToDouble(1, 365);
            LastEvaluationDate = evaluationDate;
            var r = RiskFreeRateProvider.GetRiskFreeRateAccruedValue(timespan);
            var portfolioValue = FreeRiskedPart * r;
            var numberOfShares = spot.Count();
            var riskedValues = 0.0;
            for (int i = 0; i < numberOfShares; i++)
            {
                riskedValues += spot[i] * RiskedPartArray[i];
            }
            portfolioValue += riskedValues;
            return portfolioValue;
        }
    }
}
