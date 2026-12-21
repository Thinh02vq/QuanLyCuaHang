using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHang.Class
{
    public static class InputValidator
    {
        public static bool TryParseNonNegativeDecimal(string text, out decimal value)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(text))
                return false;

            return decimal.TryParse(text.Trim(), out value) && value >= 0m;
        }

        public static bool TryParsePositiveDecimal(string text, out decimal value)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(text))
                return false;

            return decimal.TryParse(text.Trim(), out value) && value > 0m;
        }

        public static bool TryParseDiscountPercent(string text, out decimal value)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(text))
                return false;

            return decimal.TryParse(text.Trim(), out value) && value >= 0m && value <= 100m;
        }

        public static bool HasPhoneDigits(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            foreach (char c in text)
            {
                if (char.IsDigit(c))
                    return true;
            }
            return false;
        }

        public static bool IsValidDateRange(DateTime fromDate, DateTime toDate)
        {
            return fromDate.Date <= toDate.Date;
        }
    }
}
