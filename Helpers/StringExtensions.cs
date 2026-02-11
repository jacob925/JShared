using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Services;

namespace Helpers
{
    public static class StringExtensions
    {
        public static bool IsNotNullOrEmpty([NotNullWhen(true)] this string? s)
        {
            return !string.IsNullOrEmpty(s);
        }

        public static string? Test(string? messageFormat)
        {
            if (messageFormat.IsNotNullOrEmpty())
            {
                return string.Format(messageFormat, 42);
            }

            return null;
        }
        
        public static bool StartsWithAny(this string s, params string[] anyString)
        {
            if (anyString.HasItems())
            {
                foreach (var str in anyString)
                {
                    if (s.StartsWith(str, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            return false;
        }

        public static bool HasValue([NotNullWhen(true)] this string? str)
        {
            return !string.IsNullOrWhiteSpace(str);
        }

        public static string IfEmpty([NotNullWhen(false)] this string? str, string defValue)
        {
            return str != null && str.HasValue() ? str : defValue;
        }
        
        public static string Or(this string? str, string? other)
        {
            if (str.IsEmpty())
                return other ?? string.Empty;
            
            return str ?? string.Empty;
        }
        public static bool IsJson([NotNullWhen(true)] this string? str)
        {
            if (str == null || str.IsEmpty())
                return false;
            
            return str.HasValue() && str.Length >= 2 &&
                   (str.Trim().StartsWith('{') && str.Trim().EndsWith('}')) ||
                   (str.Trim().StartsWith('[') && str.Trim().EndsWith(']'));
        }
        
        public static bool IsEmpty([NotNullWhen(false)] this string? str)
        {
            return string.IsNullOrWhiteSpace(str);
        }

        public static bool Has([NotNullWhen(true)] this string? str, string search)
        {
            return str.HasValue() && str.Contains(search, StringComparison.OrdinalIgnoreCase);
        }

        public static bool Missing(this string? str, string search)
        {
            return !str.Has(search);
        }

        public static bool Is(this string? str, string compareTo)
        {
            return str != null && str.HasValue() && str.Equals(compareTo, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsAny(this string? str, params string[] compareTo)
        {
            if (str.HasValue())
            {
                foreach (var compare in compareTo)
                {
                    if (str.Equals(compare, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }

            return false;
        }

        public static string RestrictLength(this string? str, int length, bool addEllipse = true)
        {
            var newStr = str;
            if (newStr.HasValue())
            {
                if (newStr.Length > length)
                {
                    newStr = newStr.Remove(length);
                    if (addEllipse)
                        newStr += " ... ";
                }
            }
            return newStr ?? string.Empty;
        }

        public static string Description(this int val)
        {
            if (val != 11 && val % 10 == 1)
                return $"{val}st";

            if (val != 12 && val % 10 == 2)
                return $"{val}nd";

            if (val != 13 && val % 10 == 3)
                return $"{val}rd";

            return $"{val}th";
        }

        public static bool IsEmail([NotNullWhen(true)] this string? str)
        {
            if (str.IsEmpty())
                return false;
            return str.Contains("@") &&
                str.Length > 3
                && str.IndexOf("@", StringComparison.Ordinal) > 0
                && !str.EndsWith("@");
        }

        public static bool IsPhone(this string str)
        {
            if (str.IsEmpty())
                return false;
            return GetDigits(str).Length == 10;
        }

        public static string GetDigits(this string str)
        {
            if (str.IsEmpty())
                return str;

            return new string(str.Where(x => Char.IsDigit(x)).ToArray());
        }

        public static T Copy<T>(this T obj) where T : class, new()
        {
            try
            {
                // ok, the problem here is I to NOT IGNORE [JsonIgnore] attributes when I copy! Sometimes?
                
                string json = JsonConvert.SerializeObject(obj);
                var t = obj.GetType();
                var result = JsonConvert.DeserializeObject(json, t) as T;
                return result ?? new T();
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                return new T();
            }
        }

        public static byte[] GetHash(this string inputString)
        {
            HashAlgorithm algorithm = SHA256.Create();
            return algorithm.ComputeHash(Encoding.UTF8.GetBytes(inputString));
        }

        public static string GetHashString(this string inputString)
        {
            StringBuilder sb = new StringBuilder();
            foreach (byte b in GetHash(inputString))
                sb.Append(b.ToString("X2"));

            return sb.ToString();
        }

        public static string CleanupJson(this string text)
        {
            var tempText = Regex.Unescape(text);
            if (tempText.StartsWith(@"""") && tempText.EndsWith(@""""))
            {
                tempText = tempText.Substring(1, tempText.Length - 2);
            }
            return tempText;
        }

        public static bool Contains(this string text, string compareText, StringComparer stringComparer)
        {
            return text.ToLower().Contains(compareText.ToLower());
        }


        public static string? NullIf(this string str, string nullIf)
        {
            if (str.HasValue())
                if (str.Equals(nullIf, StringComparison.OrdinalIgnoreCase))
                    return null;
            return str;
        }

        public static string Combine(this string root, string path, params string[] args)
        {
            if (path.StartsWith("/", StringComparison.Ordinal))
            {
                path = path.Substring(1);
            }
            if (args == null || args.Length == 0)
            {
                return Path.Combine(root, path);
            }

            string newRoot = Path.Combine(root, path);
            foreach (var item in args)
            {
                newRoot = newRoot.Combine(item);
            }
            return newRoot;
        }

        public static string StripNonASCII(this string source)
        {
            if (source.IsEmpty())
                return source;

            return new string(source.Where(x => x < 128).ToArray());
        }

        /// <summary>
        /// Used for transaction matching
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public static string StripNonCharacters(this string source)
        {
            if (source.IsEmpty())
                return source;

            var result = new string(source.Where(x => Char.IsLetter(x)).ToArray());

            return result;
        }
        
        public static string ReplaceNonCharacters(this string source, Char replaceWith)
        {
            if (source.IsEmpty())
                return source;

            var result = new string(source.Select(x => Char.IsLetter(x) ? x : replaceWith).ToArray());

            return result;
        }

        /// <summary>
        /// Calculate percentage similarity of two strings
        /// <param name="source">Source String to Compare with</param>
        /// <param name="target">Targeted String to Compare</param>
        /// <returns>Return Similarity between two strings from 0 to 1.0</returns>
        /// </summary>
        public static double CalculateSimilarity(this string source, string target)
        {
            if ((source == null) || (target == null)) return 0.0;
            if ((source.Length == 0) || (target.Length == 0)) return 0.0;
            if (source == target) return 1.0;

            int stepsToSame = ComputeLevenshteinDistance(source, target);
            return (1.0 - (stepsToSame / (double)Math.Max(source.Length, target.Length)));
        }
        /// <summary>
        /// Returns the number of steps required to transform the source string
        /// into the target string.
        /// </summary>
        private static int ComputeLevenshteinDistance(string source, string target)
        {
            if ((source == null) || (target == null)) return 0;
            if ((source.Length == 0) || (target.Length == 0)) return 0;
            if (source == target) return source.Length;

            int sourceWordCount = source.Length;
            int targetWordCount = target.Length;

            // Step 1
            if (sourceWordCount == 0)
                return targetWordCount;

            if (targetWordCount == 0)
                return sourceWordCount;

            int[,] distance = new int[sourceWordCount + 1, targetWordCount + 1];

            // Step 2
            for (int i = 0; i <= sourceWordCount; distance[i, 0] = i++) ;
            for (int j = 0; j <= targetWordCount; distance[0, j] = j++) ;

            for (int i = 1; i <= sourceWordCount; i++)
            {
                for (int j = 1; j <= targetWordCount; j++)
                {
                    // Step 3
                    int cost = (target[j - 1] == source[i - 1]) ? 0 : 1;

                    // Step 4
                    distance[i, j] = Math.Min(Math.Min(distance[i - 1, j] + 1, distance[i, j - 1] + 1), distance[i - 1, j - 1] + cost);
                }
            }

            return distance[sourceWordCount, targetWordCount];

        }

        public static string FirstWord(this string? source)
        {
            if (source.IsEmpty())
                return string.Empty;

            var copySource = source.ReplaceNonCharacters(' ');
            
            var parts = copySource.Trim().Split(' ');
            if (parts.HasItems() && parts.Length > 0)
            {
                return parts[0];
            }
            return string.Empty;
        }

        public static string SingleLine(this string? source)
        {
            if (source.IsEmpty())
                return string.Empty;

            var result = source.Replace(Environment.NewLine, " ");
            return result;
        }

        public static string ToTitleCase(this string? source)
        {
            if (source.IsEmpty())
                return string.Empty;
            
            var parts = source.Split(' ');
            var newParts = new List<string>();
            foreach (var part in parts)
            {
                if (part.HasValue())
                {
                    var newPart = part.ToLower().ToCharArray();
                    if (Char.IsLetter(newPart[0]))
                    {
                        newPart[0] = char.ToUpper(newPart[0]);
                        newParts.Add(new string(newPart));
                    }
                }
            }
            return String.Join(" ", newParts);
        }
        
        public static string GetFileName(this string? str)
        {
            if (str.IsEmpty())
                return string.Empty;

            var index = str.LastIndexOfAny(['/', '\'']);
            if (index <= 0)
                return str;

            return str.Substring(index + 1);
        }

        public static string GetFilePath(this string? str)
        {
            if (str.IsEmpty())
                return string.Empty;

            var index = str.LastIndexOfAny(['/', '\'']);
            if (index <= 0)
                return str;

            return str.Substring(0, index);
        }
    }
}
