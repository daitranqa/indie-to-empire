using System;
using System.Collections.Generic;

namespace IndieToEmpire.Sim.Json
{
    /// <summary>Typed accessors over MiniJson output, with error messages that name the offending field.</summary>
    public static class JsonRead
    {
        /// <summary>Casts to a JSON object or throws.</summary>
        public static Dictionary<string, object> Obj(object value, string where)
        {
            if (value is Dictionary<string, object> d) return d;
            throw new FormatException(where + ": expected an object.");
        }

        /// <summary>Casts to a JSON array or throws.</summary>
        public static List<object> Arr(object value, string where)
        {
            if (value is List<object> a) return a;
            throw new FormatException(where + ": expected an array.");
        }

        /// <summary>Required field of an object.</summary>
        public static object Field(Dictionary<string, object> obj, string key, string where)
        {
            if (obj.TryGetValue(key, out object v)) return v;
            throw new FormatException(where + ": missing field '" + key + "'.");
        }

        /// <summary>Required number field.</summary>
        public static double Num(Dictionary<string, object> obj, string key, string where)
        {
            object v = Field(obj, key, where);
            if (v is double d) return d;
            throw new FormatException(where + "." + key + ": expected a number.");
        }

        /// <summary>Required integer field (numbers are rounded).</summary>
        public static int Int(Dictionary<string, object> obj, string key, string where) =>
            (int)Math.Round(Num(obj, key, where));

        /// <summary>Required string field.</summary>
        public static string Str(Dictionary<string, object> obj, string key, string where)
        {
            object v = Field(obj, key, where);
            if (v is string s) return s;
            throw new FormatException(where + "." + key + ": expected a string.");
        }

        /// <summary>Optional string field; null when missing.</summary>
        public static string OptStr(Dictionary<string, object> obj, string key) =>
            obj.TryGetValue(key, out object v) ? v as string : null;

        /// <summary>Required array of strings.</summary>
        public static List<string> StrList(Dictionary<string, object> obj, string key, string where)
        {
            var result = new List<string>();
            foreach (object item in Arr(Field(obj, key, where), where + "." + key))
            {
                if (item is string s) result.Add(s);
                else throw new FormatException(where + "." + key + ": expected only strings.");
            }
            return result;
        }
    }
}
