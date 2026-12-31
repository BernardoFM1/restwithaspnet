using System.Globalization;

namespace RESTWITHASPNET10.Utils
{
    public static class NumberHelp
    {
        public static bool IsNumeric(string strNumber)
        {
            return decimal.TryParse(
                strNumber,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out _);
        }

        public static decimal ConvertDecimal(string strNumber)
        {
            if (decimal.TryParse(
                strNumber,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out decimal decimalValue))
            {
                return decimalValue;
            }

            return 0;
        }
    }
}
