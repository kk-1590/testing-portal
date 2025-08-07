using System;
using System.Collections.Generic;

namespace StudentPortalMaterial
{
    public static class ConvertData
    {

        public static short ToInt16(object data, short defaultValue = 0)
        {
            if (data == null)
                return defaultValue;

            if (data is short)
                return (short)data;

            return (short)DataUtility.GetDataValue(data, TypeCode.Int16);
        }
        
        public static int ToInt(object data, int defaultValue = 0)
        {
            if (data == null)
                return defaultValue;

            if (data is int)
                return (int)data;

            return (int)DataUtility.GetDataValue(data, TypeCode.Int32);
        }
        
        public static long ToLong(object data, long defaultValue = 0)
        {
            if (data == null)
                return defaultValue;

            if (data is long)
                return (long)data;

            return (long)DataUtility.GetDataValue(data, TypeCode.Int64);
        }

        public static float ToFloat(object data, float defaultValue = 0)
        {
            if (data == null)
                return defaultValue;

            if (data is float)
                return (float)data;

            return (float)DataUtility.GetDataValue(data, TypeCode.Double);
        }

        public static double ToDouble(object data, double defaultValue = 0)
        {
            if (data == null)
                return defaultValue;

            if (data is double)
                return (double)data;

            return (double)DataUtility.GetDataValue(data, TypeCode.Double);
        }

        public static decimal ToDecimal(object data, decimal defaultValue = 0)
        {
            if (data == null)
                return defaultValue;

            if (data is decimal)
                return (decimal)data;

            return (decimal)DataUtility.GetDataValue(data, TypeCode.Decimal);
        }

        public static string ToString(object input, string defaultValue = "")
        {
            if (input == null)
                return defaultValue;

            return input.ToString();
        }        

        public static object ChangeType(object value, Type fieldType)
        {
            string stringValue = (value.GetType() == typeof(String)) ? (string)value : null;

            if (string.IsNullOrWhiteSpace(stringValue))
                return null;

            return Convert.ChangeType(value, fieldType);
        }

        public static bool ToBool(object input, bool defaultValue = false)
        {
            if (input == null || input == DBNull.Value)
                return defaultValue;

            return DataUtility.IsBooleanFlag(input.ToString());
        }                
    }
}
