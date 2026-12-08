using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;

internal static class Program
{
    private static int checks,
        cases;

    private static void Main()
    {
        string root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../"));
        using var document = JsonDocument.Parse(
            File.ReadAllText(Path.Combine(root, "out/renderstack-leaf-accessors/verification/fixtures.json"))
        );
        int methods = 0;
        foreach (JsonElement row in document.RootElement.EnumerateArray())
        {
            Type type = Assembly.GetExecutingAssembly().GetType(row.GetProperty("fixtureType").GetString(), true);
            object instance = Activator.CreateInstance(type);
            MethodInfo invoke = type.GetMethod(row.GetProperty("invoke").GetString());
            FieldInfo guard = type.GetField(row.GetProperty("guard").GetString());
            byte[] code = Convert.FromHexString(row.GetProperty("bytesHex").GetString());
            string pattern = row.GetProperty("pattern").GetProperty("kind").GetString();
            if (pattern == "constant")
            {
                object actual = invoke.Invoke(instance, null);
                object expected = NativeConstant(code, invoke.ReturnType);
                Check(Same(actual, expected), "Native constant differs: " + row.GetProperty("originalToken"));
                Check((int)guard.GetValue(instance) == 0x13579BDF, "Constant body changed unrelated state.");
                methods++;
                cases++;
                continue;
            }
            FieldInfo field = type.GetField(row.GetProperty("field").GetProperty("sourceName").GetString().TrimStart('@'));
            string storage = row.GetProperty("field").GetProperty("storageKind").GetString();
            List<object> values = Values(field.FieldType);
            for (int index = 0; index < values.Count; index++)
            {
                object value = values[index];
                if (pattern == "field-setter")
                {
                    field.SetValue(instance, values[(index + 1) % values.Count]);
                    Check(!Same(field.GetValue(instance), value), "Setter setup needs a different initial value.");
                    invoke.Invoke(instance, new[] { value });
                    object expected = NativeStore(code, value, storage, field.FieldType);
                    Check(Same(field.GetValue(instance), expected), "Native scalar store differs.");
                }
                else
                {
                    field.SetValue(instance, value);
                    object expected =
                        pattern == "signed-zero-predicate"
                            ? NativeSignedPredicate(code, (int)value)
                            : NativeLoad(code, value, storage, field.FieldType);
                    object actual = invoke.Invoke(instance, null);
                    Check(Same(actual, expected), "Native scalar/reference load differs.");
                    Check(Same(field.GetValue(instance), value), "Getter changed its backing field.");
                }
                Check((int)guard.GetValue(instance) == 0x13579BDF, "Leaf body changed unrelated state.");
                cases++;
            }
            if (row.GetProperty("rawBoolean").ValueKind == JsonValueKind.String)
            {
                string prefix = row.GetProperty("rawBoolean").GetString();
                MethodInfo write = type.GetMethod(prefix + "Write"),
                    read = type.GetMethod(prefix + "Read"),
                    rawInvoke = type.GetMethod(prefix + "Invoke");
                foreach (byte bits in new byte[] { 0, 1, 2, 127, 128, 255 })
                {
                    if (pattern == "field-setter")
                    {
                        write.Invoke(instance, new object[] { unchecked((byte)~bits) });
                        rawInvoke.Invoke(instance, new object[] { bits });
                        Check((byte)read.Invoke(instance, null) == bits, "Native DL store must preserve noncanonical Boolean bytes too.");
                    }
                    else
                    {
                        write.Invoke(instance, new object[] { bits });
                        Check((byte)rawInvoke.Invoke(instance, null) == bits, "Native MOVZX Boolean getter preserves the stored byte.");
                        Check((byte)read.Invoke(instance, null) == bits, "Raw Boolean getter must leave memory unchanged.");
                    }
                    Check((int)guard.GetValue(instance) == 0x13579BDF, "Raw Boolean test changed unrelated state.");
                    cases++;
                }
            }
            methods++;
        }
        Console.WriteLine("LEAF_ACCESSORS_OK methods=" + methods + " cases=" + cases + " checks=" + checks);
    }

    // Interpret the selected, complete opcode templates independently of C# source statements.
    private static object NativeConstant(byte[] code, Type returns)
    {
        int value;
        if (code.Length == 3 && code[0] == 0xB0 && code[1] == 1 && code[2] == 0xC3)
            value = 1;
        else if (code.Length == 3 && (code[0] == 0x32 || code[0] == 0x33) && code[1] == 0xC0 && code[2] == 0xC3)
            value = 0;
        else if (code.Length == 6 && code[0] == 0xB8 && code[5] == 0xC3)
            value = BitConverter.ToInt32(code, 1);
        else
            throw new InvalidOperationException("Unknown native constant template.");
        if (returns == typeof(bool))
            return value != 0;
        if (returns == typeof(int))
            return value;
        if (returns == typeof(uint))
            return unchecked((uint)value);
        Check(value == 0 && !returns.IsValueType, "Only zero native reference constants are modeled.");
        return null;
    }

    private static bool NativeSignedPredicate(byte[] code, int value)
    {
        Check(
            code.Length == 8
                && code[0] == 0x83
                && code[1] == 0x79
                && code[3] == 0
                && code[4] == 0x0F
                && code[5] == 0x9E
                && code[6] == 0xC0
                && code[7] == 0xC3,
            "Signed predicate must be CMP32 zero / SETLE / RET."
        );
        uint bits = unchecked((uint)value);
        // SUB zero cannot overflow: SETLE = ZF || SF != OF.
        return bits == 0 || (bits & 0x80000000u) != 0;
    }

    private static object NativeLoad(byte[] code, object memoryValue, string kind, Type returns)
    {
        Check(code[^1] == 0xC3, "Native leaf must end in RET.");
        if (code[0] == 0x48 && code[1] == 0x8B)
        {
            Check(
                !returns.IsValueType && kind is "CLASS" or "STRING" or "OBJECT" or "SZARRAY" or "GENERICINST",
                "MOV RAX models a reference field here."
            );
            return memoryValue;
        }
        object scalar = returns.IsEnum ? Convert.ChangeType(memoryValue, Enum.GetUnderlyingType(returns)) : memoryValue;
        object result;
        if (code[0] == 0x8B && kind == "I4")
            result = BitConverter.ToInt32(BitConverter.GetBytes((int)scalar));
        else if (code[0] == 0x8B && kind == "U4")
            result = BitConverter.ToUInt32(BitConverter.GetBytes((uint)scalar));
        else if (code[0] == 0x0F && code[1] == 0xB6 && kind == "U1")
            result = (byte)scalar;
        else if (code[0] == 0x0F && code[1] == 0xB6 && kind == "BOOLEAN")
            result = (bool)scalar;
        else if (code[0] == 0x0F && code[1] == 0xBE && kind == "I1")
            result = (sbyte)scalar;
        else if (code[0] == 0x0F && code[1] == 0xB7 && kind == "U2")
            result = (ushort)scalar;
        else if (code[0] == 0x0F && code[1] == 0xB7 && kind == "CHAR")
            result = (char)scalar;
        else if (code[0] == 0x0F && code[1] == 0xBF && kind == "I2")
            result = (short)scalar;
        else if (code[0] == 0xF3 && code[1] == 0x0F && code[2] == 0x10 && kind == "R4")
            result = BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits((float)scalar));
        else if (code[0] == 0xF2 && code[1] == 0x0F && code[2] == 0x10 && kind == "R8")
            result = BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits((double)scalar));
        else
            throw new InvalidOperationException("Native load/template metadata mismatch.");
        return returns.IsEnum ? Enum.ToObject(returns, result) : result;
    }

    private static object NativeStore(byte[] code, object value, string kind, Type field)
    {
        Check(code[^1] == 0xC3, "Native store must end in RET.");
        if (code[0] == 0x89)
            Check(kind is "I4" or "U4", "EDX store width/type.");
        else if (code[0] == 0x88)
            Check(kind is "BOOLEAN" or "U1", "DL store width/type.");
        else if (code[0] == 0xF3 && code[1] == 0x0F && code[2] == 0x11)
            Check(kind == "R4", "XMM1 store width/type.");
        else if (code[0] == 0xF2 && code[1] == 0x0F && code[2] == 0x11)
            Check(kind == "R8", "XMM1 store width/type.");
        else
            throw new InvalidOperationException("Unknown native scalar store template.");
        // The selected instructions copy argument bits without conversion/arithmetic.
        return value;
    }

    private static List<object> Values(Type type)
    {
        if (type.IsEnum)
        {
            var result = new List<object>();
            foreach (object value in Values(Enum.GetUnderlyingType(type)))
                result.Add(Enum.ToObject(type, value));
            return result;
        }
        if (type == typeof(bool))
            return new() { false, true };
        if (type == typeof(byte))
            return new() { (byte)0, (byte)1, (byte)127, (byte)128, byte.MaxValue };
        if (type == typeof(sbyte))
            return new() { sbyte.MinValue, (sbyte)-1, (sbyte)0, (sbyte)1, sbyte.MaxValue };
        if (type == typeof(ushort))
            return new() { (ushort)0, (ushort)1, (ushort)32767, (ushort)32768, ushort.MaxValue };
        if (type == typeof(short))
            return new() { short.MinValue, (short)-1, (short)0, (short)1, short.MaxValue };
        if (type == typeof(char))
            return new() { '\0', 'A', '\uD800', '\uFFFF' };
        if (type == typeof(int))
            return new() { int.MinValue, -1, 0, 1, int.MaxValue };
        if (type == typeof(uint))
            return new() { 0u, 1u, 0x7FFFFFFFu, 0x80000000u, uint.MaxValue };
        if (type == typeof(float))
            return new()
            {
                BitConverter.Int32BitsToSingle(unchecked((int)0x7FC01234)),
                BitConverter.Int32BitsToSingle(unchecked((int)0xFFC04321)),
                float.NegativeInfinity,
                -float.MaxValue,
                -0.0f,
                0.0f,
                1.25f,
                float.Epsilon,
                float.PositiveInfinity,
            };
        if (type == typeof(double))
            return new()
            {
                BitConverter.Int64BitsToDouble(unchecked((long)0x7FF8000000001234)),
                double.NegativeInfinity,
                -double.MaxValue,
                -0.0d,
                0.0d,
                1.25d,
                double.Epsilon,
                double.PositiveInfinity,
            };
        if (type == typeof(string))
            return new() { null, "", new string('x', 3), new string('x', 3) };
        if (type.IsArray)
            return new() { null, new object[0], new object[] { new object() } };
        return new() { null, new object(), new object() };
    }

    private static bool Same(object actual, object expected)
    {
        if (expected is float single)
            return actual is float value && BitConverter.SingleToInt32Bits(value) == BitConverter.SingleToInt32Bits(single);
        if (expected is double number)
            return actual is double value && BitConverter.DoubleToInt64Bits(value) == BitConverter.DoubleToInt64Bits(number);
        if (expected == null)
            return actual == null;
        if (!expected.GetType().IsValueType)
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
