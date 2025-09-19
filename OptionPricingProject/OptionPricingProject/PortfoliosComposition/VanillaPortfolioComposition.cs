
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PricingLibrary.Utilities;
using PricingLibrary.Utilities.MarketDataFeed;
using PricingLibrary.FinancialProducts;
using OptionPricing.DataSimulation;
using PricingLibrary.Computations;

namespace OptionPricing
{
    /// <summary>
    /// Class that computes the composition of a portfolio containing a VanillaCall
    /// </summary>
    public class VanillaPortfolioComposition: PortfolioComposition
    {
        /// <summary>
        /// Available amount of the risky asset
        /// </summary>
        public double RiskedPart { get; set; }

        /// <summary>
        /// Constructor of the composition of a portfolio containing a VanillaCall
        /// </summary>
        /// <param name="riskedPart"> Amount of the risk-free asset</param>
        /// <param name="freeRiskedPart"> Amount of the risky asset</param>
        /// <param name="lastEvaluationDate"> Last date of evaluation of the portfolio</param>
        public VanillaPortfolioComposition(double riskedPart, double freeRiskedPart, DateTime lastEvaluationDate)
        {
            RiskedPart = riskedPart;
            FreeRiskedPart = freeRiskedPart;
            LastEvaluationDate = lastEvaluationDate;
        }

        /// <summary>
        /// Function that calculates the value of the portfolio containing a VanillaCall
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
            return RiskedPart * spot[0] + FreeRiskedPart * r;
        }
    }

};
