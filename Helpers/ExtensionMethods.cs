using System.Globalization;
using Services;

namespace Helpers
{
    public static class ExtensionMethods
    {
        public static bool IsNull(this object val)
        {
            return val == null;
        }

        public static bool IsNotNull(this object val)
        {
            return val != null;
        }

        public static string AsMoney(this long val)
        {
            return String.Format("{0:$#,###,###,##0}", val);
        }

        public static long AsLong(this double val)
        {
            return (long)(Math.Round(val, 0));
        }

        public static string? ToFixedString(this float? val, int decimals = 1)
        {
            if (val.HasValue)
            {
                return val.Value.ToString($"N{decimals}", CultureInfo.InvariantCulture);
            }

            return "0";
        }
        
        public static string? ToFixedString(this double val, int decimals = 1)
        {
            return val.ToString($"N{decimals}", CultureInfo.InvariantCulture);
        }

        public static bool In<T>(this T t,params T[] values){
            return values.Contains(t);
        }
        
        public static long? NullIfZero(this long val)
        {
            if (val <= 0)
                return null;
            return val;
        }

        public static string AsMoney(this double val)
        {
            return String.Format("{0:$#,###,###,##0.00}", val);
        }

        public static string AsMoney(this double? val)
        {
            if (val.HasValue)
                return String.Format("{0:$#,###,###,##0.00}", val.Value);
            return string.Empty;
        }

        public static string AsShortAmount(this double? val)
        {
            if (val.HasValue)
            {
                // shorten to M (Millions) or K (Thousands) or B (Billions)
                double d = val.Value;

                if (d > 1000000000) // billion
                {
                    return string.Format("{0:#,###,###,##0.##}B", (d / 1000000000.0));
                }

                if (d > 1000000) // million
                {
                    return string.Format("{0:#,###,###,##0.##}M", (d / 1000000.0));
                }

                if (d > 1000) // thousand
                {
                    return string.Format("{0:#,###,###,##0.##}K", (d / 1000.0));
                }

                return String.Format("{0:#,###,###,##0.00}", d);
            }

            return string.Empty;
        }

        public static string AsMoney(this decimal val)
        {
            return String.Format("{0:$#,###,###,##0.00}", val);
        }

        public static string AsMoney(this decimal? val)
        {
            if (val.HasValue)
                return String.Format("{0:$#,###,###,##0.00}", val);
            
            return string.Empty;
        }

        public static string AsDisplay(this long val)
        {
            return String.Format("{0:#,###,###,##0}", val);
        }

        public static string AsDisplay(this decimal val)
        {
            return String.Format("{0:#,###,###,##0.############}", val);
        }

        public static string AsPrettyDisplay(this decimal val)
        {
            return String.Format("{0:#,###,###,##0.00##########}", val);
        }

        public static long AsLong(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return 0;
            }

            var temp = new string(str.Where(x => Char.IsDigit(x) || x == '.').ToArray());
            // if there are multiple "." then remove the last one
            if (string.IsNullOrWhiteSpace(temp))
            {
                return 0;
            }

            return (long)Math.Round(double.Parse(temp.FixedDecimals()), 0);
        }

        public static string FixedDecimals(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return str;

            while (str.Count(x => x == '.') > 1)
            {
                str = str.Remove(str.LastIndexOf('.'), 1);
            }

            return str;
        }

        public static string AsMoney(this string val)
        {
            if (val == null)
                return string.Empty;

            return String.Format("{0:$#,###,###,##0.00}", val.AsDouble());
        }

        public static string AsNumberString(this string val)
        {
            if (val == null)
                return string.Empty;

            return String.Format("{0:#,###,###,##0}", val.AsDouble());
        }

        public static DateTime AsDateTime(this string val)
        {
            if (val == null)
                return default(DateTime);

            try
            {
                return DateTime.Parse(val);
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                return default(DateTime);
            }
        }

        public static DateTime? AsDateTimeOrNull(this string val)
        {
            if (val == null)
                return default(DateTime);

            try
            {
                return DateTime.Parse(val);
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                return null;
            }
        }

        public static double AsDouble(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return 0;
            }

            var temp = new string(str.Where(x => Char.IsDigit(x) || x == '.').ToArray());
            if (string.IsNullOrWhiteSpace(temp))
            {
                return 0;
            }

            // multiple decimals? Drop the last one
            return double.Parse(temp.FixedDecimals());
        }
        
        public static float AsFloat(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return 0;
            }

            var temp = new string(str.Where(x => Char.IsDigit(x) || x == '.').ToArray());
            if (string.IsNullOrWhiteSpace(temp))
            {
                return 0;
            }

            // multiple decimals? Drop the last one
            return float.Parse(temp.FixedDecimals());
        }

        public static decimal AsDecimal(this string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return 0;
            }

            var temp = new string(str.Where(x => Char.IsDigit(x) || x == '.' || x == '-').ToArray());
            if (string.IsNullOrWhiteSpace(temp))
            {
                return 0;
            }

            // multiple decimals? Drop the last one
            return decimal.Parse(temp.FixedDecimals());
        }

        public static decimal AsInteger(this string str)
        {
            if (string.IsNullOrWhiteSpace(str))
            {
                return 0;
            }

            var temp = new string(str.Where(x => Char.IsDigit(x) || x == '.' || x == '-').ToArray());
            if (string.IsNullOrWhiteSpace(temp))
            {
                return 0;
            }

            // multiple decimals? Drop the last one
            return (int)Math.Round(decimal.Parse(temp.FixedDecimals()));
        }

        public static bool IsEqualTo<T>(this IList<T>? list1, IList<T>? list2)
        {
            if (list1 == null && list2 == null)
                return true;

            if (list1 == null || list2 == null)
                return false;

            if (list1.Count != list2.Count)
                return false;

            if (list1.Count == 0)
                return true;

            for (int i = 0; i < list1.Count(); i++)
            {
                var l1Item = list1[i];
                var l2Item = list2[i];

                if (l1Item == null)
                    return (l2Item == null);

                if (l2Item == null)
                    return false;

                if (!l1Item.Equals(l2Item))
                    return false;
            }

            return true;
        }


        public static string AsPrettyString(this int day)
        {
            var suffix = (day % 10 == 1 && day != 11) ? "st"
                : (day % 10 == 2 && day != 12) ? "nd"
                : (day % 10 == 3 && day != 13) ? "rd"
                : "th";

            return $"{day}{suffix}";
        }
    }
}