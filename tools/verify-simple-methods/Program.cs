using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;

internal static class Program
{
    private static int checks;
    private static int cases;

    private static int Main(string[] args)
    {
        try
        {
            string root = args.Length == 1 ? Path.GetFullPath(args[0]) : Directory.GetCurrentDirectory();
            using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "evidence/simple-method-candidates.json")));
            int index = 0;
            foreach (JsonElement candidate in document.RootElement.GetProperty("selected").EnumerateArray())
            {
                Type type = Assembly.GetExecutingAssembly().GetType("GameAssembly.MethodVerification.Case" + index++, true);
                object instance = Activator.CreateInstance(type);
                MethodInfo method = type.GetMethod("Invoke");
                string pattern = candidate.GetProperty("pattern").GetProperty("kind").GetString();
                if (pattern == "constant")
                {
                    object actual = method.Invoke(instance, null);
                    string kind = candidate.GetProperty("returnType").GetProperty("kind").GetString();
                    if (kind == "BOOLEAN")
                        Check(
                            (bool)actual == (candidate.GetProperty("pattern").GetProperty("value").GetInt32() != 0),
                            "AL boolean constant"
                        );
                    else
                        Check(actual == null, "RAX null constant");
                    cases++;
                    continue;
                }
                FieldInfo field = type.GetField(candidate.GetProperty("field").GetProperty("name").GetString());
                foreach (object value in Values(field.FieldType))
                {
                    field.SetValue(instance, value);
                    object actual = method.Invoke(instance, null);
                    if (pattern == "signed-zero-predicate")
                    {
                        // CMP r/m32,0 followed by SETLE: ZF || SF!=OF.
                        // Subtraction of zero cannot overflow; SF is bit31.
                        uint native = unchecked((uint)(int)value);
                        bool zero = native == 0,
                            sign = (native & 0x80000000u) != 0;
                        Check((bool)actual == (zero || sign), "signed CMP/SETLE flags");
                    }
                    else
                        Check(Same(actual, value), "native field load preserves value/reference/bits");
                    Check(Same(field.GetValue(instance), value), "getter does not alter field");
                    cases++;
                }
            }
            Check(index == 20, "all promoted bodies covered");
            Console.WriteLine("MAIN_SIMPLE_METHODS_OK methods=" + index + " cases=" + cases + " checks=" + checks);
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine("MAIN_SIMPLE_METHODS_FAILED " + error);
            return 1;
        }
    }

    private static IEnumerable<object> Values(Type type)
    {
        if (type == typeof(bool))
            return new object[] { false, true };
        if (type == typeof(int))
            return new object[] { int.MinValue, -1, 0, 1, int.MaxValue };
        if (type == typeof(float))
            return new object[]
            {
                BitConverter.Int32BitsToSingle(unchecked((int)0x7FC01234)),
                float.NegativeInfinity,
                -0.0f,
                0.0f,
                1.25f,
                float.MaxValue,
                float.PositiveInfinity,
            };
        if (type == typeof(string))
            return new object[] { null, "", new string('x', 3) };
        if (type.IsArray)
            return new object[] { null, Array.CreateInstance(type.GetElementType(), 0), Array.CreateInstance(type.GetElementType(), 2) };
        throw new NotSupportedException("Isolated verification type: " + type);
    }

    private static bool Same(object actual, object expected)
    {
        if (expected is float number)
            return actual is float value && BitConverter.SingleToInt32Bits(value) == BitConverter.SingleToInt32Bits(number);
        if (expected == null || expected is string || expected is Array)
            return ReferenceEquals(actual, expected);
        return Equals(actual, expected);
    }

    private static void Check(bool condition, string message)
    {
        checks++;
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
