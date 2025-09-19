using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PricingLibrary.FinancialProducts;
using PricingLibrary.Utilities.MarketDataFeed;
using System.Runtime.InteropServices;

namespace OptionPricing
{   /// <summary>
    /// SuperClass representing the market data 
    /// </summary>
    abstract public class Market : IEstimation
    {
        /// <summary>
        /// The Option covered
        /// </summary>
        public IOption SeedOption { get;  protected set; }

        /// <summary>
        /// The first calculation date
        /// </summary>
        public DateTime startDate { get;  protected set; }

        /// <summary>
        /// List that contains the market data
        /// </summary>
        public List<DataFeed> ListeMarket { get; protected set; }

        /// <summary>
        /// Dictionnary that contains the market data,date as key
        /// </summary>
        public Dictionary<DateTime, DataFeed> dictioMarket { get; set; }

        /// <summary>
        /// function that returns the price of an asset at a given date
        /// </summary>
        /// <param name="date">the date: Datetime Object</param>
        /// <param name="id"> the asset Id: String </param>
        /// <returns></returns>
        abstract public decimal getSpot(DateTime date, string id);

        /// <summary>
        /// function that returns a dictionnary representing the market data
        /// </summary>
        /// <returns>market data dictionnary</returns>
        public Dictionary<DateTime, DataFeed> getDictioMarket()
        {
            Dictionary<DateTime, DataFeed> dictSortie = new Dictionary<DateTime, DataFeed>();

            foreach (var elem in ListeMarket)
            {
                dictSortie[elem.Date] = elem;
            }
            return dictSortie;
        }
        // import WRE dlls
        [DllImport(@"C:\Users\ensimag\Desktop\projetDotNet\wre-ensimag-c-4.1.dll", EntryPoint = "WREmodelingCov", CallingConvention = CallingConvention.Cdecl)]
        public static extern int WREmodelingCov(ref int returnsSize, ref int nbSec, double[,] secReturns, double[,] covMatrix, ref int info);
        [DllImport(@"C:\Users\ensimag\Desktop\projetDotNet\wre-ensimag-c-4.1.dll", EntryPoint = "WREmodelingCorr", CallingConvention = CallingConvention.Cdecl)]
        public static extern int WREmodelingCorr(ref int returnsSize, ref int nbSec, double[,] secReturns, double[,] corrMatrix, ref int info);
        [DllImport(@"C:\Users\ensimag\Desktop\projetDotNet\wre-ensimag-c-4.1.dll", EntryPoint = "WREmodelingLogReturns", CallingConvention = CallingConvention.Cdecl)]
        public static extern int WREmodelingLogReturns(ref int nbValues, ref int nbAssets, double[,] assetValues, ref int horizon, double[,] assetReturns, ref int info);
        /// <summary>
        /// Function that transforms that ListMarket to a Matrix
        /// </summary>
        /// <returns> Market Data matrix</returns>
        public double[,] marketToMatrix()
        {
            var numberOfDates = ListeMarket.Count;
            var numberOfAssets = ListeMarket.ElementAt(0).PriceList.Count;
            var inputs = new double[numberOfDates, numberOfAssets];
            var dictioDataFeed = dictioMarket;
            var sortedDates = dictioDataFeed.Keys.ToList();
            sortedDates.Sort();
            sortedDates.Reverse();
            for (int j = 0; j < numberOfAssets; j++)
            {
                for (int i = 0; i < numberOfDates; i++)
                {
                    //the dates will be sorted on the creation of the market which contains list of datafeed 
                    var currentDataFeed = dictioDataFeed[sortedDates.ElementAt(i)];
                    double currentTerm = (double)currentDataFeed.PriceList[SeedOption.UnderlyingShareIds.ElementAt(j)];
                    inputs[i, j] = currentTerm;
                }
            }
            return inputs;
        }

        /// <summary>
        /// intermediate function that returns the correlation matrix 
        /// </summary>
        /// <param name="inputs"> log returns </param>
        /// <returns>the correlation matrix</returns>
        public double[,] getCorrMatrix(double[,] inputs)
        {

            int dataSize = inputs.GetLength(0);
            int nbAssets = inputs.GetLength(1);
            double[,] corrMatrix = new double[nbAssets, nbAssets];
            int info = 0;
            int res;
            res = WREmodelingCorr(ref dataSize, ref nbAssets, inputs, corrMatrix, ref info);
            if (res != 0)
            {
                throw new Exception("Error: WREmodelingCorr encountred a problem. see info parameter for more details");
            }
            return corrMatrix;
        }
        /// <summary>
        /// intermediate function that returns the covariance matrix 
        /// </summary>
        /// <param name="inputs"> log returns </param>
        /// <returns>the covariance matrix</returns>
        public double[,] getCovMatrix(double[,] inputs)
        {
            int dataSize = inputs.GetLength(0);
            int nbAssets = inputs.GetLength(1);
            double[,] covMatrix = new double[nbAssets, nbAssets];
            int info = 0;
            int res;
            res = WREmodelingCov(ref dataSize, ref nbAssets, inputs, covMatrix, ref info);
            if (res != 0)
            {
                if (res < 0)
                    throw new Exception("ERROR: WREmodelingCov encountred a problem. See info parameter for more details");
                else
                    throw new Exception("WARNING: WREmodelingCov encountred a problem. See info parameter for more details");
            }
            return covMatrix;
        }
        
        /// <summary>
        /// Function that gives the logReturns matrix 
        /// </summary>
        /// <param name="inputs">the market data matrix</param>
        /// <returns>log Returns</returns>
        public double[,] getLogReturns(double[,] inputs)
        {

            int dataSize = inputs.GetLength(0);
            int nbAssets = inputs.GetLength(1);
            double[,] logReturns = new double[dataSize - 1, nbAssets];
            int info = 0;
            int horizon = 1;
            int res;
            res = WREmodelingLogReturns(ref dataSize, ref nbAssets, inputs, ref horizon, logReturns, ref info);
            if (res != 0)
            {
                if (res < 0)
                    throw new Exception("ERROR: WREmodelingLogReturns encountred a problem. See info parameter for more details");
                else
                    throw new Exception("WARNING: WREmodelingLogReturns encountred a problem. See info parameter for more details");
            }
            return logReturns;
        }

        /// <summary>
        /// Function that is called to calculate the volatility vector 
        /// </summary>
        /// <param name="fenetre"> Estimation window of the parameter</param>
        /// <returns> the Volatility vector</returns>
        public double[] GenerateVolatilityVector(int fenetre)
        {
            double[,] inputs = marketToMatrix();

            double[,] inputsFenetre = new double[fenetre, inputs.GetLength(1)];

            for (int i = 0; i < fenetre; i++)
            {
                for (int j = 0; j < inputs.GetLength(1); j++)
                {
                    inputsFenetre[i, j] = inputs[i, j];
                }
            }
            var logInputs = getLogReturns(inputsFenetre);
            var matrixCov = getCovMatrix(logInputs);
            double[] listVolat = new double[matrixCov.GetLength(0)];
            for (int i = 0; i < listVolat.GetLength(0); i++)
            {
                listVolat[i] = Math.Sqrt(matrixCov[i, i]) * Math.Sqrt(365);
            }
            return listVolat;
        }

        /// <summary>
        /// the function called to calculate the correlation matrix 
        /// </summary>
        /// <param name="fenetre">Estimation window of the parameter</param>
        /// <returns>the correlation matrix </returns>
        public double[,] GeneratecorrelationMatrix(int fenetre)
        {
            var inputs = marketToMatrix();
            double[,] inputsFenetre = new double[fenetre, inputs.GetLength(1)];

            for (int i = 0; i < fenetre; i++)
            {
                for (int j = 0; j < inputs.GetLength(1); j++)
                {
                    inputsFenetre[i, j] = inputs[i, j];
                }
            }
            var logInputs = getLogReturns(inputsFenetre);
            return getCorrMatrix(logInputs);
        }


    }
}
