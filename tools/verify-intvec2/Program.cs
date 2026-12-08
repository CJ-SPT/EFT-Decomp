using System;
using System.Collections.Generic;

internal static class Program
{
    private static int checks,
        cases;

    private static void Check(bool value, string message)
    {
        checks++;
        if (!value)
            throw new Exception(message);
    }

    private static void Pair(IntVec2 value, int x, int y, string message)
    {
        Check(value.X == x && value.Y == y, message);
    }

    private static int Register(long value) => unchecked((int)(value & 0xFFFFFFFFL));

    private static int Product(int a, int b) => Register((long)a * b);

    private static void SameFloat(float actual, float expected, string message)
    {
        Check(
            float.IsNaN(expected)
                ? float.IsNaN(actual)
                : BitConverter.SingleToInt32Bits(actual) == BitConverter.SingleToInt32Bits(expected),
            message
        );
    }

    private static void Throws<T>(Action action, string message)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            Check(true, message);
            return;
        }
        throw new Exception(message);
    }

    private static float NativeMagnitude(int x, int y)
    {
        // Independent low32 register model: squares fit individually in Int64,
        // their sum fits UInt64, then the result is interpreted as signed Int32.
        ulong xSquare = (ulong)((long)x * x);
        ulong ySquare = (ulong)((long)y * y);
        int sum = unchecked((int)((xSquare + ySquare) & 0xFFFFFFFFUL));
        return (float)Math.Sqrt((double)sum);
    }

    private static void Main()
    {
        Arithmetic();
        Geometry();
        EqualityAndHash();
        DivisionFailures();
        Console.WriteLine($"INTVEC2_METHODS_OK methods=13 cases={cases} checks={checks}");
    }

    private static void Arithmetic()
    {
        int[] boundaries = { int.MinValue, int.MinValue + 1, -65536, -46341, -1, 0, 1, 46340, 65535, int.MaxValue - 1, int.MaxValue };
        var pairs = new List<(int x, int y, int z, int w, int d)>();
        foreach (int x in boundaries)
        foreach (int y in boundaries)
            pairs.Add((x, y, y, x, y));
        uint random = 0xAB387F19;
        int Next()
        {
            random = unchecked(random * 1664525u + 1013904223u);
            return unchecked((int)random);
        }
        for (int i = 0; i < 512; i++)
            pairs.Add((Next(), Next(), Next(), Next(), Next()));
        foreach (var (x, y, z, w, d) in pairs)
        {
            var a = new IntVec2(x, y);
            var b = new IntVec2(z, w);
            Pair(a + b, Register((long)x + z), Register((long)y + w), "ADD wraps each component");
            Pair(a - b, Register((long)x - z), Register((long)y - w), "SUB wraps each component");
            Pair(-a, Register(0L - x), Register(0L - y), "NEG wraps int.MinValue");
            Pair(a * d, Product(x, d), Product(y, d), "right scalar low32 IMUL");
            Pair(d * a, Product(d, x), Product(d, y), "left scalar low32 IMUL");
            Pair(a * b, Product(x, z), Product(y, w), "component low32 IMUL");
            if (d != 0 && !(d == -1 && (x == int.MinValue || y == int.MinValue)))
            {
                Pair(a / d, (int)((long)x / d), (int)((long)y / d), "IDIV signed quotient truncates toward zero");
            }
            Pair(a, x, y, "operators do not mutate left input");
            Pair(b, z, w, "operators do not mutate right input");
            cases++;
        }
        Pair(new IntVec2(5, -5) / 2, 2, -2, "signed division uses truncation, not floor");
        cases++;
        Pair(-new IntVec2(int.MinValue, int.MaxValue), int.MinValue, -int.MaxValue, "unary minimum remains wrapped");
        cases++;
    }

    private static void Geometry()
    {
        var pairs = new List<(int x, int y)>
        {
            (0, 0),
            (3, 4),
            (-3, 4),
            (46340, 0),
            (46341, 0),
            (50000, 0),
            (65536, 0),
            (int.MinValue, 0),
            (int.MaxValue, int.MinValue),
            (int.MaxValue, int.MaxValue),
        };
        uint random = 0x3C753C82;
        for (int i = 0; i < 512; i++)
        {
            random = unchecked(random * 1103515245u + 12345u);
            int x = unchecked((int)random);
            random = unchecked(random * 1103515245u + 12345u);
            pairs.Add((x, unchecked((int)random)));
        }
        foreach (var (x, y) in pairs)
        {
            var a = new IntVec2(x, y);
            var b = new IntVec2(unchecked(-y), unchecked(x + 1));
            SameFloat(a.Length, NativeMagnitude(x, y), "Length uses signed wrapped int32 square sum before double sqrt");
            int dx = Register((long)a.X - b.X),
                dy = Register((long)a.Y - b.Y);
            SameFloat(IntVec2.Distance(a, b), NativeMagnitude(dx, dy), "Distance wraps subtraction before squaring/sqrt");
            SameFloat(IntVec2.Distance(a, a), 0f, "same value distance is positive zero");
            Pair(a, x, y, "geometry does not mutate receiver/value");
            cases++;
        }
        SameFloat(new IntVec2(3, 4).Length, 5f, "3-4-5 length");
        Check(float.IsNaN(new IntVec2(50000, 0).Length), "overflowed negative square sum returns NaN");
        SameFloat(new IntVec2(65536, 0).Length, 0f, "square sum wraps completely to zero");
        SameFloat(
            IntVec2.Distance(new IntVec2(int.MinValue, 0), new IntVec2(int.MaxValue, 0)),
            1f,
            "subtraction wrap occurs before length"
        );
        cases++;
    }

    private static void EqualityAndHash()
    {
        int[] values = { int.MinValue, -46341, -1, 0, 1, 46340, int.MaxValue };
        foreach (int x in values)
        foreach (int y in values)
        foreach (int rx in values)
        foreach (int ry in values)
        {
            var a = new IntVec2(x, y);
            var b = new IntVec2(rx, ry);
            bool expected = x == rx && y == ry;
            Check((a == b) == expected && (a != b) != expected, "paired equality/inequality checks both32-bit components");
            Check(a.Equals((object)b) == expected, "boxed Equals follows component equality");
            int expectedHash = unchecked((int)((uint)x ^ ((uint)y << 2)));
            Check(a.GetHashCode() == expectedHash, "hash is X xor(Y shifted2), not a generic hash combiner");
            cases++;
        }
        var value = new IntVec2(5, 8);
        Check(!value.Equals(null), "boxed Equals null false");
        Check(!value.Equals(5) && !value.Equals("5,8"), "boxed Equals rejects unrelated types");
        Check(!value.Equals(new OtherPair { X = 5, Y = 8 }), "same fields on another value type do not qualify");
        Check(!value.Equals(new ThrowingEquals()), "never calls the other object's Equals");
        IntVec2? present = value,
            missing = null;
        Check(value.Equals((object)present) && !value.Equals((object)missing), "nullable boxing uses exact underlying struct type or null");
        Check(new IntVec2(0, 1).GetHashCode() == new IntVec2(4, 0).GetHashCode(), "original hash collision is preserved");
        cases++;
    }

    private static void DivisionFailures()
    {
        Throws<DivideByZeroException>(() => _ = new IntVec2(0, 1) / 0, "reconstructed managed zero denominator exception");
        Throws<OverflowException>(() => _ = new IntVec2(int.MinValue, 7) / -1, "reconstructed X division overflow exception");
        Throws<OverflowException>(() => _ = new IntVec2(7, int.MinValue) / -1, "reconstructed Y division overflow exception");
        Pair(new IntVec2(int.MinValue, int.MaxValue) / int.MinValue, 1, 0, "minimum divisor valid quotients");
        cases++;
    }

    private struct OtherPair
    {
        public int X,
            Y;
    }

    private sealed class ThrowingEquals
    {
        public override bool Equals(object value) => throw new Exception("Unexpected external Equals");

        public override int GetHashCode() => 0;
    }
}
