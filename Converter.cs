using System;

namespace CurrencyConverterApp
{
    public class Converter
    {
     
        private decimal usdRate;
        private decimal eurRate;

        public Converter(decimal usdRate, decimal eurRate)
        {
            this.usdRate = usdRate;
            this.eurRate = eurRate;
        }

        public decimal ConvertFromUahToUsd(decimal amount)
        {
            return amount / usdRate;
        }

        public decimal ConvertFromUsdToUah(decimal amount)
        {
            return amount * usdRate;
        }

        public decimal ConvertFromUahToEur(decimal amount)
        {
            return amount / eurRate;
        }

        public decimal ConvertFromEurToUah(decimal amount)
        {
            return amount * eurRate;
        }
    }
}
