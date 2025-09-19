namespace OptionPricing
{
    /// <summary>
    /// The Estimator Interface
    /// </summary>
    interface IEstimation
    {
        /// <summary>
        /// Function that generates the correlationMatrix based on the prices of assets 
        /// </summary>
        /// <param name="fenetre"> Estimation window of the paramters </param>
        /// <returns> The correlation matrix </returns>
        double[,] GeneratecorrelationMatrix(int fenetre);


        /// <summary>
        /// Function that returns the Volatility vector based on the prices of  assets 
        /// </summary>
        /// <param name="fenetre"> Estimation window of the paramters </param>
        /// <returns> the volatility vector </returns>
        double[] GenerateVolatilityVector(int fenetre);
       
    }
}