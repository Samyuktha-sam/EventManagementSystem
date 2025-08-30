using System;
using System.Configuration;
using System.Linq;

namespace Cin7
{
    public class Config
    {
        #region " Structs "

        public struct Keys
        {
            public const string ActiveConnection = "ActiveConnection";
            public const string DatabaseServer = "DatabaseServer";
        }

        #endregion

        #region " Methods "

        public static string Read(string Key)
        {
            return ConfigurationManager.AppSettings[Key];
        }

        public static T Read<T>(string Key, char Seperator = ',')
        {
            switch(typeof(T).Name)
            {
                case "Int32":
                    return (T)(object)Convert.ToInt32(Read(Key));

                case "Int16":
                    return (T)(object)Convert.ToInt16(Read(Key));

                case "Int64":
                    return (T)(object)Convert.ToInt64(Read(Key));

                case "Single":
                    return (T)(object)Convert.ToSingle(Read(Key));

                case "Decimal":
                    return (T)(object)Convert.ToDecimal(Read(Key));

                case "Double":
                    return (T)(object)Convert.ToDouble(Read(Key));

                case "Boolean":
                    return (T)(object)Convert.ToBoolean(Read(Key));

                case "Byte":
                    return (T)(object)Convert.ToByte(Read(Key));

                case "DateTime":
                    return (T)(object)Convert.ToDateTime(Read(Key));

                case "String[]":
                    return (T)(object)Read(Key).Split(Seperator);

                case "Int32[]":
                    return (T)(object)Read(Key).Split(Seperator).Select(I => Convert.ToInt32(I));

                case "Int16[]":
                    return (T)(object)Read(Key).Split(Seperator).Select(I => Convert.ToInt16(I));

                case "Int64[]":
                    return (T)(object)Read(Key).Split(Seperator).Select(I => Convert.ToInt64(I));

                case "Single[]":
                    return (T)(object)Read(Key).Split(Seperator).Select(I => Convert.ToSingle(I));

                case "Decimal[]":
                    return (T)(object)Read(Key).Split(Seperator).Select(I => Convert.ToDecimal(I));

                case "Double[]":
                    return (T)(object)Read(Key).Split(Seperator).Select(I => Convert.ToDouble(I));

                default:
                    return (T)(object)ConfigurationManager.AppSettings[Key];
            }
        }

        public static string GetActiveConnectionString()
        {
            return ConfigurationManager.ConnectionStrings[Read(Keys.ActiveConnection)].ConnectionString;
        }

        public static string GetConnectionString(string ConnectionName)
        {
            return ConfigurationManager.ConnectionStrings[ConnectionName].ConnectionString;
        }

        #endregion
    }
}