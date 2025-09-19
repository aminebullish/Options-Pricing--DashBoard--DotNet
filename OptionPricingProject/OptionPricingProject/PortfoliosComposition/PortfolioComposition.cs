using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptionPricing
{    
    /// <summary>
    /// Super class that computes the composition of the portfolio
    /// </summary>
    public abstract class PortfolioComposition
    {
        /// <summary>
        /// Avaialble amount of the risk free asset
        /// </summary>
        public double FreeRiskedPart { get; set; }
        
        /// <summary>
        /// Date of the last evaluation of the portfolio
        /// </summary>
        public DateTime LastEvaluationDate { get; set; }
        
        /// <summary>
        /// Function that calculates the value of the portfolio
        /// </summary>
        /// <param name="spot">Array containing the values of the spots </param>
        /// <param name="evaluationDate"> Date in which we evaluate the portfolio</param>
        /// <returns></returns>
        public abstract double GetPortfolioValue(double[] spot, DateTime evaluationDate);

    }
}
