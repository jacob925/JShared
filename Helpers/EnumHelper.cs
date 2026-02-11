using System.ComponentModel;

namespace Helpers
{
    public static class EnumHelper
    {
        public static string? DescriptionAttr<T>(this T source)
        {
            var name = source?.ToString() ?? string.Empty;
            var fi = source?.GetType().GetField(name);
            if (fi == null)
                return null;

            DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(
                typeof(DescriptionAttribute), false);

            if (attributes.Length > 0) return attributes[0].Description;
            return source?.ToString() ?? string.Empty;
        }

        public static long OrderByAttr<T>(this T? source)
        {
            if (source == null) return 0;
            
            var name = source?.ToString() ?? string.Empty;
            var fi = source?.GetType().GetField(name);
            if (fi == null)
                return 0;

            OrderByAttribute[] attributes = (OrderByAttribute[])fi.GetCustomAttributes(
                typeof(OrderByAttribute), false);

            if (attributes.Length > 0) return attributes[0].OrderBy;
            return 0;
        }

        public static List<string> GetDescriptions<T>()
        {
            List<(long, string)> results = [];
            var canSort = true;
            foreach (var item in Enum.GetValues(typeof(T)))
            {
                var order = item.OrderByAttr();
                string? desc = item.DescriptionAttr();
                if (desc.HasValue())
                {
                    if (order == -1)
                        canSort = false;
                    results.Add((order, desc));
                }
            }

            if (canSort)
                results = results.OrderBy(x => x.Item1).ToList();

            return results.Select(x => x.Item2).ToList();
        }

       
        public static T? GetEnumValueFromDescription<T>(string? description)
        {
            foreach (var item in Enum.GetValues(typeof(T)))
            {
                string? desc = item.DescriptionAttr();
                if (desc.HasValue())
                {
                    if (desc == description)
                        return (T)item;
                }
            }

            return default(T);
        }
    }
}
