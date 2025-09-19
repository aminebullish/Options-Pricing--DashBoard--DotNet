using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PricingLibrary.Computations;
using PricingLibrary.FinancialProducts;

namespace OptionPricing
{
    public static class OptionConst
    {
        public static readonly Share firstShare = new Share("vanilla", "1");
        public static readonly Share secondShare = new Share("chocolat", "2");
        public static Share[] shares = new Share[] { firstShare, secondShare };
        public static double[] weights = new double[] { 0.5, 0.5 };
        public static readonly VanillaCall firstOption = new VanillaCall("option", firstShare, new DateTime(2016, 04, 05), 8.0);
        public static readonly BasketOption firstBasket = new BasketOption("basket",shares,weights,new DateTime(2016,04,05),8.0);
    }
}
