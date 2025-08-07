using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace StudentPortalMaterial
{
    public static class DataUtility
    {

        public const int BYTE = 1;
        public const int KB = 1024;
        public const int MB = KB * 1024;
        public const int GB = MB * 1024;

        public static string FormatedSize(long nSize)
        {
            string size;

            if (nSize > GB)
            {
                nSize = nSize / GB;
                size = nSize.ToString() + " GB";
            }
            else if (nSize > MB)
            {
                nSize = nSize / MB;
                size = (nSize).ToString() + " MB";
            }
            else if (nSize > KB)
            {
                nSize = nSize / KB;
                size = nSize.ToString() + " KB";
            }
            else
            {
                size = nSize.ToString() + " Bytes";
            }

            return size;
        }

        public static string FullName(string firstName, string middleName, string lastName)
        {
            if (middleName.Trim() != "" &&
                firstName.Trim() != "")
            {
                return firstName.Trim() + " " + middleName.Trim() + " " + lastName.Trim();
            }
            else if (firstName.Trim() == "" &&
                     middleName.Trim() != "")
            {
                return middleName.Trim() + " " + lastName.Trim();
            }
            else if (firstName.Trim() != "" &&
                     middleName.Trim() == "")
            {
                return firstName.Trim() + " " + lastName.Trim();
            }

            return lastName.Trim();
        }

        public static string FullName(string title, string firstName, string middleName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(title))
                return FullName(firstName, middleName, lastName);

            return $"{title} {FullName(firstName, middleName, lastName)}".Trim();
        }

        public static string Address(string baseAdd, string city, string state, string country, string zip, string baseAdd2 = "", string baseAdd3 = "")
        {
            string fullAddress = "";

            fullAddress += baseAdd;

            if (fullAddress != "" &&
                baseAdd2 != "")
            {
                fullAddress += ", " + baseAdd2;
            }
            else
            {
                fullAddress += baseAdd2;
            }

            if (fullAddress != "" &&
                baseAdd3 != "")
            {
                fullAddress += ", " + baseAdd3;
            }
            else
            {
                fullAddress += baseAdd3;
            }

            if (fullAddress != "" &&
                city != "")
            {
                fullAddress += ", " + city;
            }
            else
            {
                fullAddress += city;
            }

            if (fullAddress != "" &&
                state != "")
            {
                fullAddress += ", " + state;
            }
            else
            {
                fullAddress += state;
            }

            if (fullAddress != "" &&
                country != "")
            {
                fullAddress += ", " + country;
            }
            else
            {
                fullAddress += country;
            }

            if (fullAddress != "" &&
                zip != "")
            {
                fullAddress += " - " + zip;
            }
            else
            {
                fullAddress += zip;
            }

            return fullAddress;
        }

        public static bool IsHtmlEncoded(string displayText)
        {
            if (!string.IsNullOrWhiteSpace(displayText))
            {
                if ((displayText.IndexOf("&lt;") != -1) || (displayText.IndexOf("&gt;") != -1)
                    || (displayText.IndexOf("&apos;") != -1)
                    || (displayText.IndexOf("&quot;") != -1)
                    || (displayText.IndexOf("&amp;") != -1)
                    || (displayText.IndexOf("&nbsp;") != -1)
                    || (displayText.IndexOf("&#146;") != -1)
                    )
                    return true;
            }

            return false;
        }

        public static string HtmlDecode(string inputString)
        {
            if (!string.IsNullOrWhiteSpace(inputString))
            {
                inputString = inputString.Replace("&amp;", "&");
                inputString = inputString.Replace("&lt;", "<");
                inputString = inputString.Replace("&gt;", ">");
                inputString = inputString.Replace("&nbsp;", " ");
            }

            return inputString;
        }

        public static string CleanHtmlString(string inputString, int maxLength)
        {
            if (!string.IsNullOrEmpty(inputString))
            {
                inputString = inputString.Trim();

                inputString.Replace("'", "''");
                inputString.Replace("--", "- -");

                if (inputString.Length > maxLength)
                {
                    inputString = inputString.Substring(0, maxLength);
                }
            }
            return inputString;
        }

        public static string TruncatedString(string original, int length)
        {
            if (original.Length > length)
            {
                original = original.Substring(0, length - 3) + "..";
            }

            return original;
        }

        public static string DisplayStringWithBreak(string inputString)
        {
            return inputString.Replace("\r\n", "<br />");
        }

        public static bool IsValidDates(DateTime startDate, DateTime? endDate = null)
        {
            if (endDate == null)
                endDate = DateTime.Now;

            int compareValue = startDate.CompareTo(endDate);

            return compareValue == 0 || compareValue < 0;
        }

        public static bool IsBooleanFlag(string val)
        {
            bool obj = false;

            if (!string.IsNullOrWhiteSpace(val))
            {
                val = val.Trim().ToLower();
                if (val == "1" || val == "t" || val == "true" || val == "y" || val == "yes" || val == "ok")
                {
                    obj = true;
                }
            }

            return obj;
        }

        public static object GetNativeDefaultVal(TypeCode typeCode)
        {
            if (typeCode == TypeCode.Int32 || typeCode == TypeCode.Int64 || typeCode == TypeCode.Int16
                || typeCode == TypeCode.Double || typeCode == TypeCode.Decimal)
            {
                return 0;
            }

            if (typeCode == TypeCode.DateTime)
                return DateTime.MinValue;

            if (typeCode == TypeCode.Boolean)
                return false;

            if (typeCode == TypeCode.String)
                return "";

            return null;
        }

        public static bool IsModelProperty(object model, string propertyName)
        {
            var type = model.GetType();

            if (type == null)
                return false;

            System.Reflection.PropertyInfo pinfo = type.GetProperty(propertyName);

            var field = type.GetField(propertyName);

            if (pinfo == null && field == null)
                return false;

            return true;
        }

        public static List<T> ConvertList<T>(object[] list, T defaultValue)
        {
            if (list == null)
                return null;

            var newList = new List<T>();

            foreach (var item in list)
            {
                newList.Add(GetData<T>(item, defaultValue));
            }

            return newList;
        }

        public static decimal Round(decimal value, short decimalPlaces)
        {
            return Math.Round(value, decimalPlaces);
        }

        public static double Round(double value, short decimalPlaces)
        {
            return Math.Round(value, decimalPlaces);
        }

        public static bool IsValidNumeric(int data, int min, int max)
        {
            if (min == 0 && max == 0)
                return data > 0;

            return data >= min && data <= max;
        }

        public static bool IsValidDecimal(decimal data, decimal min, decimal max)
        {
            if (min == 0 && max == 0)
                return data > 0;

            return data >= min && data <= max;
        }

        public static string EmailFormat(string body, string fromEmail, string toEmails, string CCEmails, bool IsBodyHTML, string subject)
        {
            StringBuilder builder = new StringBuilder();
            string newline = "";
            if (IsBodyHTML)
            {
                builder.Append("<span style=\"font-size:10pt;font-family:verdana;\" >");
                newline = "<br/>";
            }
            else
                newline = "\r\n";

            builder.AppendFormat("From: {0}{1}", fromEmail, newline);
            builder.AppendFormat("To: {0}{1}", toEmails, newline);
            if (!string.IsNullOrEmpty(CCEmails))
                builder.AppendFormat("CC: {0}{1}", CCEmails, newline);
            builder.AppendFormat("Subject: {0}{1}", subject, newline);

            if (IsBodyHTML)
                builder.Append("</span>");

            builder.Append(newline);

            if (!IsBodyHTML)
                body = body.Replace("<", "&lt;").Replace(">", "&gt;");

            builder.Append(body);

            return builder.ToString();
        }

        public static object GetBaseData(string value, object defaultData)
        {
            if (defaultData == null)
                return value;

            var typeCode = Type.GetTypeCode(defaultData.GetType());

            return GetDataValue(value, typeCode);
        }

        public static T GetData<T>(object value, T defaultValue)
        {
            if (value == null)
                return defaultValue;

            var typeCode = Type.GetTypeCode(typeof(T));

            if (typeof(T) == value.GetType())
                return (T)value;

            object objectValue = GetDataValue(value, typeCode);

            return (T)objectValue;
        }

        internal static object GetDataValue(object value, Type fieldType)
        {
            if (value == null)
                return null;

            if (value.GetType() == fieldType)
                return value;

            if (fieldType == typeof(Guid))
                return new Guid(value.ToString());

            if (fieldType.IsEnum)
            {
                if (!string.IsNullOrWhiteSpace(value.ToString()))
                    return Enum.Parse(fieldType, value.ToString().Replace(" ", ""));
            }

            return GetDataValue(value, Type.GetTypeCode(fieldType));
        }

        public static object GetDataValue(object value, TypeCode typeCode)
        {
            if (value == null)
            {
                return null;
            }

            object objectValue = null;

            switch (typeCode)
            {
                case TypeCode.Boolean:
                    objectValue = DataUtility.IsBooleanFlag(value.ToString());
                    break;

                case TypeCode.DateTime:

                    var dt = DateTime.MinValue;

                    if (value is DateTime)
                        dt = (DateTime)value;
                    else
                        DateTime.TryParse(value.ToString(), out dt);

                    objectValue = dt;

                    break;

                case TypeCode.Decimal:
                    if (value is decimal)
                    {
                        objectValue = value;
                    }
                    else if (value is float)
                    {
                        objectValue = Convert.ToDecimal(value);
                    }
                    else
                    {
                        decimal doubleValue;
                        decimal.TryParse(value.ToString(), out doubleValue);

                        objectValue = doubleValue;
                    }
                    break;

                case TypeCode.Double:
                    if (value is double)
                    {
                        objectValue = value;
                    }
                    else
                    {
                        double doubleValue;
                        double.TryParse(value.ToString(), out doubleValue);

                        objectValue = doubleValue;
                    }
                    break;

                case TypeCode.Int64:

                    if (value is long)
                    {
                        objectValue = value;
                    }
                    else if (value is Int32 || value is Int16)
                    {
                        objectValue = Convert.ToInt64(value);
                    }
                    else
                    {
                        long longValue;
                        Int64.TryParse(value.ToString(), out longValue);

                        objectValue = longValue;
                    }

                    break;

                case TypeCode.Int32:
                    if (value is Int32)
                        objectValue = value;
                    else if (value is Int16 || value is decimal || value is double)
                    {
                        objectValue = Convert.ToInt32(value);
                    }
                    else
                    {
                        var valType = value.GetType();
                        int number = 0;

                        if (valType.IsEnum)
                            number = Convert.ToInt32(value);
                        else
                            int.TryParse(value.ToString(), out number);

                        objectValue = number;
                    }
                    break;

                case TypeCode.Int16:
                    if (value is Int16)
                        objectValue = value;
                    else if (value is Int16 || value is decimal || value is double)
                    {
                        objectValue = Convert.ToInt16(value);
                    }
                    else
                    {
                        var valType = value.GetType();
                        Int16 number = 0;

                        if (valType.IsEnum)
                            number = Convert.ToInt16(value);
                        else
                            Int16.TryParse(value.ToString(), out number);

                        objectValue = number;
                    }
                    break;

                case TypeCode.String:
                    objectValue = value.ToString();
                    break;

                default:
                    objectValue = value;
                    break;
            }

            return objectValue;
        }

        public static T GetDictionaryValue<T>(Dictionary<string, object> source, string key, T defaultValue)
        {
            if (source == null || string.IsNullOrWhiteSpace(key) || !source.ContainsKey(key) || source[key] == null)
            {
                return defaultValue;
            }

            var sourceValue = source[key];

            var type = typeof(T);

            if (sourceValue.GetType() != type)
            {
                return defaultValue;
            }

            return (T)Convert.ChangeType(source[key], typeof(T));
        }

        public static bool IsAlphaNumeric(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return true;

            return text.All(char.IsLetterOrDigit);
        }

        public static bool IsNumeric(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            return text.All(char.IsDigit);
        }

        public static bool IsEmpty(string text)
        {
            return string.IsNullOrWhiteSpace(text);
        }

        public static string ToUpper(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            return text.ToUpper();
        }

        public static string ToLower(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            return text.ToLower();
        }

        public static bool IsValidEmail(string email, bool isGlaEmail = false)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var exp = isGlaEmail ? @"^([a-zA-Z0-9_\-\.]+)@(gla.ac.in)$" : @"^([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$";

            var regex = new Regex(exp, RegexOptions.CultureInvariant | RegexOptions.Singleline);

            return regex.IsMatch(email);
        }

        public static bool IsValidMobileNo(string mobileNo)
        {
            if (string.IsNullOrWhiteSpace(mobileNo))
                return false;

            var regex = new Regex(@"^^[56789]\d{9}$$", RegexOptions.CultureInvariant | RegexOptions.Singleline);

            return regex.IsMatch(mobileNo);
        }

        public static string ToTitle(string Text)
        {
            if (string.IsNullOrWhiteSpace(Text))
                return string.Empty;

            var textInfo = new CultureInfo("en-US", false).TextInfo;

            return textInfo.ToTitleCase(Text.ToLower());
        }

        public static string NumbersToWords(int inputNumber)
        {
            int inputNo = inputNumber;

            if (inputNo == 0)
                return "Zero";

            int[] numbers = new int[4];
            int first = 0;
            int u, h, t;

            var sb = new StringBuilder();

            if (inputNo < 0)
            {
                sb.Append("Minus ");
                inputNo = -inputNo;
            }

            string[] words0 = {"" ,"One ", "Two ", "Three ", "Four ",
            "Five " ,"Six ", "Seven ", "Eight ", "Nine "};
            string[] words1 = {"Ten ", "Eleven ", "Twelve ", "Thirteen ", "Fourteen ",
            "Fifteen ","Sixteen ","Seventeen ","Eighteen ", "Nineteen "};
            string[] words2 = {"Twenty ", "Thirty ", "Forty ", "Fifty ", "Sixty ",
            "Seventy ","Eighty ", "Ninety "};
            string[] words3 = { "Thousand ", "Lakh ", "Crore " };

            numbers[0] = inputNo % 1000; // units
            numbers[1] = inputNo / 1000;
            numbers[2] = inputNo / 100000;
            numbers[1] = numbers[1] - 100 * numbers[2]; // thousands
            numbers[3] = inputNo / 10000000; // crores
            numbers[2] = numbers[2] - 100 * numbers[3]; // lakhs

            for (int i = 3; i > 0; i--)
            {
                if (numbers[i] != 0)
                {
                    first = i;
                    break;
                }
            }
            for (int i = first; i >= 0; i--)
            {
                if (numbers[i] == 0) continue;
                u = numbers[i] % 10; // ones
                t = numbers[i] / 10;
                h = numbers[i] / 100; // hundreds
                t = t - 10 * h; // tens
                if (h > 0) sb.Append(words0[h] + "Hundred ");
                if (u > 0 || t > 0)
                {
                    if (h > 0 || i == 0) sb.Append("and ");
                    if (t == 0)
                        sb.Append(words0[u]);
                    else if (t == 1)
                        sb.Append(words1[u]);
                    else
                        sb.Append(words2[t - 2] + words0[u]);
                }
                if (i != 0) sb.Append(words3[i - 1]);
            }
            return sb.ToString().TrimEnd();
        }

        public static string ToRoman(int number)
        {
            if ((number < 0) || (number > 3999)) throw new ArgumentOutOfRangeException("insert value betwheen 1 and 3999");
            
            if (number < 1) return string.Empty;
            if (number >= 1000) return "M" + ToRoman(number - 1000);
            if (number >= 900) return "CM" + ToRoman(number - 900);
            if (number >= 500) return "D" + ToRoman(number - 500);
            if (number >= 400) return "CD" + ToRoman(number - 400);
            if (number >= 100) return "C" + ToRoman(number - 100);
            if (number >= 90) return "XC" + ToRoman(number - 90);
            if (number >= 50) return "L" + ToRoman(number - 50);
            if (number >= 40) return "XL" + ToRoman(number - 40);
            if (number >= 10) return "X" + ToRoman(number - 10);
            if (number >= 9) return "IX" + ToRoman(number - 9);
            if (number >= 5) return "V" + ToRoman(number - 5);
            if (number >= 4) return "IV" + ToRoman(number - 4);
            if (number >= 1) return "I" + ToRoman(number - 1);

            throw new ArgumentOutOfRangeException("something bad happened");
        }

        public static int FromRoman(string roman)
        {
            var sum = 0;
            
            var romanNumbersDictionary = new Dictionary<char, int>
            {
                { 'I', 1 },
                { 'V', 5 },
                { 'X', 10 },
                { 'L', 50 },
                { 'C', 100 },
                { 'D', 500 },
                { 'M', 1000 }
            };

            int num = 0;

            for (int i = 0; i < roman.Length; i++)
            {
                var currentRomanChar = roman[i];

                romanNumbersDictionary.TryGetValue(currentRomanChar, out num);

                if (i + 1 < roman.Length && romanNumbersDictionary[roman[i + 1]] > romanNumbersDictionary[currentRomanChar])
                {
                    sum -= num;
                }
                else
                {
                    sum += num;
                }
            }

            return sum;
        }

        #region DateFormat       

        public static string ToDateToday()
        {
            return DateTime.Now.ToString("MM/dd/yyyy");
        }

        public static string ToDBDateToday()
        {
            return ToDBDate(DateTime.Now);
        }

        public static string ToDBDateTimeToday()
        {
            return ToDBDateTime(DateTime.Now);
        }

        public static string ToDBDate(DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd");
        }

        public static string ToDBDateTime(DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd HH:mm:ss");
        }

        public static string ToDisplayDate(string dateTime, bool withTime = false)
        {
            var dt = DateTime.MinValue;

            DateTime.TryParse(dateTime, out dt);

            return ToDisplayDate(dt, withTime);
        }

        public static string ToDisplayDate(DateTime dt, bool withTime = false)
        {
            return dt.ToString($"dd.MM.yyyy{(!withTime ? "" : " hh:mm:ss tt")}");
        }

        public static DateTime? ToDateFromTextOrNull(string date)
        {
            if (string.IsNullOrWhiteSpace(date)) return null;

            var dateTime = DateTime.MinValue;

            DateTime.TryParse(date, out dateTime);

            return dateTime;
        }

        #endregion DateFormat
    }

}
