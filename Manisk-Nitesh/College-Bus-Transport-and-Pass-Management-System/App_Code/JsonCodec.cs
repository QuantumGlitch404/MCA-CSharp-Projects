using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;

/// <summary>
/// Small JSON codec for this academic Web Forms application.
/// Avoids an explicit System.Web.Extensions assembly dependency.
/// Accepts only ordinary JSON values and limits depth and input size.
/// </summary>
public sealed class JsonCodec
{
    private const int MaxDepth = 32;
    private const int MaxInputLength = 1024 * 1024;

    public string Serialize(object value)
    {
        var output = new StringBuilder();
        Write(value, output, 0);
        return output.ToString();
    }

    public T Deserialize<T>(string json) where T : class
    {
        if (json == null || json.Length > MaxInputLength)
            throw new FormatException("JSON response is missing or too large.");
        var parser = new Parser(json);
        object result = parser.ReadValue(0);
        parser.SkipWhitespace();
        if (!parser.AtEnd) throw new FormatException("Unexpected trailing JSON content.");
        var typed = result as T;
        if (typed == null) throw new FormatException("Unexpected JSON root type.");
        return typed;
    }

    private static void Write(object value, StringBuilder output, int depth)
    {
        if (depth > MaxDepth) throw new FormatException("JSON nesting limit exceeded.");
        if (value == null || value == DBNull.Value) { output.Append("null"); return; }
        var s = value as string;
        if (s != null) { WriteString(s, output); return; }
        if (value is bool) { output.Append((bool)value ? "true" : "false"); return; }
        if (value is char) { WriteString(value.ToString(), output); return; }
        Type type = value.GetType();
        if (type.IsEnum) { WriteString(value.ToString(), output); return; }
        switch (Type.GetTypeCode(type))
        {
            case TypeCode.Byte: case TypeCode.SByte: case TypeCode.Int16:
            case TypeCode.UInt16: case TypeCode.Int32: case TypeCode.UInt32:
            case TypeCode.Int64: case TypeCode.UInt64: case TypeCode.Decimal:
                output.Append(Convert.ToString(value, CultureInfo.InvariantCulture)); return;
            case TypeCode.Double: case TypeCode.Single:
                double n = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                if (Double.IsInfinity(n) || Double.IsNaN(n))
                    throw new FormatException("Invalid JSON number.");
                output.Append(Convert.ToString(value, CultureInfo.InvariantCulture)); return;
        }
        var map = value as IDictionary;
        if (map != null)
        {
            output.Append('{'); bool first = true;
            foreach (DictionaryEntry entry in map)
            {
                if (!first) output.Append(','); first = false;
                WriteString(Convert.ToString(entry.Key, CultureInfo.InvariantCulture), output);
                output.Append(':'); Write(entry.Value, output, depth + 1);
            }
            output.Append('}'); return;
        }
        var seq = value as IEnumerable;
        if (seq != null)
        {
            output.Append('['); bool first = true;
            foreach (object item in seq)
            {
                if (!first) output.Append(','); first = false;
                Write(item, output, depth + 1);
            }
            output.Append(']'); return;
        }
        // Anonymous objects used for JWT claims, AI requests and payment orders.
        output.Append('{'); bool firstProperty = true;
        foreach (PropertyInfo prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!prop.CanRead || prop.GetIndexParameters().Length != 0) continue;
            if (!firstProperty) output.Append(','); firstProperty = false;
            WriteString(prop.Name, output); output.Append(':');
            Write(prop.GetValue(value, null), output, depth + 1);
        }
        output.Append('}');
    }

    private static void WriteString(string value, StringBuilder output)
    {
        output.Append('"');
        foreach (char c in value)
        {
            switch (c)
            {
                case '"': output.Append("\\\""); break;
                case '\\': output.Append("\\\\"); break;
                case '\b': output.Append("\\b"); break;
                case '\f': output.Append("\\f"); break;
                case '\n': output.Append("\\n"); break;
                case '\r': output.Append("\\r"); break;
                case '\t': output.Append("\\t"); break;
                default:
                    if (c < 0x20) output.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                    else output.Append(c);
                    break;
            }
        }
        output.Append('"');
    }

    private sealed class Parser
    {
        private readonly string data;
        private int index;
        public Parser(string input) { data = input; }
        public bool AtEnd { get { return index == data.Length; } }
        public void SkipWhitespace()
        {
            while (index < data.Length &&
                   (data[index] == ' ' || data[index] == '\t' || data[index] == '\r' || data[index] == '\n')) index++;
        }
        private bool Take(char c)
        {
            SkipWhitespace();
            if (index < data.Length && data[index] == c) { index++; return true; }
            return false;
        }
        private void Expect(char c)
        {
            if (!Take(c)) throw new FormatException("Malformed JSON near character " + index.ToString(CultureInfo.InvariantCulture) + ".");
        }
        public object ReadValue(int depth)
        {
            if (depth > MaxDepth) throw new FormatException("JSON nesting limit exceeded.");
            SkipWhitespace();
            if (AtEnd) throw new FormatException("Unexpected end of JSON.");
            char c = data[index];
            if (c == '{') return ReadObject(depth + 1);
            if (c == '[') return ReadArray(depth + 1);
            if (c == '"') return ReadString();
            if (c == 't') { Literal("true"); return true; }
            if (c == 'f') { Literal("false"); return false; }
            if (c == 'n') { Literal("null"); return null; }
            if (c == '-' || (c >= '0' && c <= '9')) return ReadNumber();
            throw new FormatException("Invalid JSON value near character " + index.ToString(CultureInfo.InvariantCulture) + ".");
        }
        private Dictionary<string, object> ReadObject(int depth)
        {
            Expect('{'); var result = new Dictionary<string, object>(StringComparer.Ordinal);
            if (Take('}')) return result;
            do
            {
                SkipWhitespace(); if (AtEnd || data[index] != '"') throw new FormatException("Expected a JSON property name.");
                string key = ReadString(); Expect(':'); object value = ReadValue(depth);
                if (result.ContainsKey(key)) throw new FormatException("Duplicate JSON property.");
                result.Add(key, value);
                if (Take('}')) return result;
                Expect(',');
            } while (true);
        }
        private List<object> ReadArray(int depth)
        {
            Expect('['); var result = new List<object>();
            if (Take(']')) return result;
            do
            {
                result.Add(ReadValue(depth));
                if (Take(']')) return result;
                Expect(',');
            } while (true);
        }
        private string ReadString()
        {
            Expect('"'); var output = new StringBuilder();
            while (index < data.Length)
            {
                char c = data[index++];
                if (c == '"') return output.ToString();
                if (c < 0x20) throw new FormatException("Unescaped control character in JSON string.");
                if (c != '\\') { output.Append(c); continue; }
                if (AtEnd) throw new FormatException("Incomplete JSON escape.");
                char esc = data[index++];
                switch (esc)
                {
                    case '"': output.Append('"'); break;
                    case '\\': output.Append('\\'); break;
                    case '/': output.Append('/'); break;
                    case 'b': output.Append('\b'); break;
                    case 'f': output.Append('\f'); break;
                    case 'n': output.Append('\n'); break;
                    case 'r': output.Append('\r'); break;
                    case 't': output.Append('\t'); break;
                    case 'u':
                        if (index + 4 > data.Length) throw new FormatException("Incomplete Unicode JSON escape.");
                        int number = 0;
                        for (int i = 0; i < 4; i++)
                        {
                            char h = data[index++]; int x = h >= '0' && h <= '9' ? h - '0' :
                                h >= 'a' && h <= 'f' ? h - 'a' + 10 :
                                h >= 'A' && h <= 'F' ? h - 'A' + 10 : -1;
                            if (x < 0) throw new FormatException("Invalid Unicode JSON escape.");
                            number = (number << 4) | x;
                        }
                        output.Append((char)number); break;
                    default: throw new FormatException("Unknown JSON escape sequence.");
                }
            }
            throw new FormatException("Unterminated JSON string.");
        }
        private object ReadNumber()
        {
            int start = index;
            if (data[index] == '-') index++;
            if (AtEnd) throw new FormatException("Invalid JSON number.");
            if (data[index] == '0') index++;
            else
            {
                if (data[index] < '1' || data[index] > '9') throw new FormatException("Invalid JSON number.");
                while (!AtEnd && data[index] >= '0' && data[index] <= '9') index++;
            }
            bool floating = false;
            if (!AtEnd && data[index] == '.')
            {
                floating = true; index++;
                if (AtEnd || data[index] < '0' || data[index] > '9') throw new FormatException("Invalid JSON decimal.");
                while (!AtEnd && data[index] >= '0' && data[index] <= '9') index++;
            }
            if (!AtEnd && (data[index] == 'e' || data[index] == 'E'))
            {
                floating = true; index++;
                if (!AtEnd && (data[index] == '+' || data[index] == '-')) index++;
                if (AtEnd || data[index] < '0' || data[index] > '9') throw new FormatException("Invalid JSON exponent.");
                while (!AtEnd && data[index] >= '0' && data[index] <= '9') index++;
            }
            string literal = data.Substring(start, index - start);
            long integer;
            if (!floating && Int64.TryParse(literal, NumberStyles.Integer, CultureInfo.InvariantCulture, out integer)) return integer;
            decimal money;
            if (Decimal.TryParse(literal, NumberStyles.Float, CultureInfo.InvariantCulture, out money)) return money;
            double n;
            if (Double.TryParse(literal, NumberStyles.Float, CultureInfo.InvariantCulture, out n) && !Double.IsNaN(n) && !Double.IsInfinity(n)) return n;
            throw new FormatException("JSON number is out of range.");
        }
        private void Literal(string expected)
        {
            if (index + expected.Length > data.Length ||
                String.CompareOrdinal(data, index, expected, 0, expected.Length) != 0)
                throw new FormatException("Malformed JSON literal.");
            index += expected.Length;
        }
    }
}
