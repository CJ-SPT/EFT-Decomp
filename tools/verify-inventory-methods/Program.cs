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

    private static void SameFloat(float actual, float expected, string message)
    {
        Check(BitConverter.SingleToInt32Bits(actual) == BitConverter.SingleToInt32Bits(expected), message);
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

    private static void Main()
    {
        try
        {
            WeightAndTemplates();
            Sizes();
            Discard();
            Ammunition();
            Console.WriteLine($"INVENTORY_METHODS_OK methods=15 cases={cases} checks={checks}");
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            Environment.ExitCode = 1;
        }
    }

    private static void WeightAndTemplates()
    {
        foreach (int count in new[] { int.MinValue, -1, 0, 1, 2, 17, 16777217, int.MaxValue })
        foreach (
            float weight in new[] { -0f, 0f, -3.25f, 1.75f, float.Epsilon, float.MaxValue, float.NegativeInfinity, float.PositiveInfinity }
        )
        {
            var item = new WeightOverride { Value = weight, StackObjectsCount = count };
            // The native CVTDQ2PS operand is count when count>0, otherwise integer 1.
            float nativeFactor = count > 0 ? (float)count : 1f;
            SameFloat(item.TotalWeight, nativeFactor * weight, "stack weight, including signed zero/overflow/underflow");
            Check(item.Calls == 1, "Weight virtual getter called exactly once");
            cases++;
        }
        var mutating = new WeightOverride
        {
            Value = 4f,
            StackObjectsCount = -8,
            ChangeCount = true,
        };
        SameFloat(mutating.TotalWeight, 12f, "Weight call precedes stack-count read");
        cases++;
        var throwing = new WeightOverride { Fail = true, StackObjectsCount = 0 };
        Throws<ProbeFailure>(() => _ = throwing.TotalWeight, "Weight exception propagates");
        cases++;
        foreach (int bits in new[] { unchecked((int)0x7FC12345), unchecked((int)0xFFC12345) })
        {
            var template = new ItemTemplate { Weight = BitConverter.Int32BitsToSingle(bits) };
            var item = new Item(template);
            SameFloat(item.InspectWeight(), template.Weight, "Template weight getter preserves NaN payload");
            cases++;
        }
        foreach (bool hidden in new[] { false, true })
        {
            var template = new ItemTemplate
            {
                Weight = -2.5f,
                Width = int.MinValue,
                Height = int.MaxValue,
                NotShownInSlot = hidden,
            };
            var item = new TemplateOverride(template);
            Check(ReferenceEquals(item.Template, template), "virtual Template identity");
            item.Calls = 0;
            SameFloat(item.InspectWeight(), -2.5f, "Weight delegates to virtual Template");
            Check(item.Calls == 1, "Weight one Template call");
            item.Calls = 0;
            Check(item.Width == int.MinValue && item.Calls == 1, "Width one Template call and signed int32 value");
            item.Calls = 0;
            Check(item.Height == int.MaxValue && item.Calls == 1, "Height one Template call and signed int32 value");
            item.Calls = 0;
            Check(item.NotShownInSlot == hidden && item.Calls == 1, "NotShownInSlot one Template call");
            item.Calls = 0;
            Check(item.ShownInSlot == !hidden && item.Calls == 1, "ShownInSlot reads/inverts Template field");
            cases++;
        }
        var nullItem = new Item();
        Check(nullItem.Template == null, "null backing Template identity");
        Throws<NullReferenceException>(() => _ = nullItem.InspectWeight(), "Weight null Template");
        Throws<NullReferenceException>(() => _ = nullItem.Width, "Width null Template");
        Throws<NullReferenceException>(() => _ = nullItem.Height, "Height null Template");
        Throws<NullReferenceException>(() => _ = nullItem.NotShownInSlot, "NotShownInSlot null Template");
        Throws<NullReferenceException>(() => _ = nullItem.ShownInSlot, "ShownInSlot null Template");
        cases++;
        foreach (int? limit in new int?[] { null, 0, -1, int.MinValue, int.MaxValue })
        foreach (bool spawned in new[] { false, true })
        {
            var template = new ItemTemplate();
            var item = new Item(template, limit, spawned);
            Check(ReferenceEquals(item.Template, template), "base Template returns backing reference");
            Check(item.DiscardLimit == limit, "Nullable backing getter preserves HasValue/value");
            Check(item.SpawnedInSession == spawned, "Boolean backing getter");
            cases++;
        }
    }

    private static void Sizes()
    {
        foreach (int x in new[] { 0, 1, -1, int.MinValue, int.MaxValue })
        foreach (int y in new[] { 0, 4, -9, int.MinValue, int.MaxValue })
        {
            var vector = new IntVec2(x, y);
            Check(vector.X == x && vector.Y == y, "IntVec2 native int32 pair constructor");
            var item = new Dimensions { X = x, Y = y };
            var size = item.CalculateCellSize();
            Check(size.X == x && size.Y == y, "CalculateCellSize pair layout");
            Check(string.Join(",", item.Log) == "Width,Height", "virtual Width then Height exactly once");
            foreach (int rotation in new[] { 0, 1, 2, -1, int.MinValue, int.MaxValue })
            {
                var rotating = new CellOverride(x, y);
                var result = rotating.CalculateRotatedSize((ItemRotation)rotation);
                Check(
                    result.X == (rotation == 0 ? x : y) && result.Y == (rotation == 0 ? y : x),
                    "nonzero rotation swaps both signed halves"
                );
                Check(rotating.Calls == 1, "CalculateRotatedSize calls virtual CalculateCellSize once");
                cases++;
            }
            cases++;
        }
        var mutable = new Dimensions
        {
            X = 2,
            Y = 3,
            ChangeHeight = true,
        };
        var changed = mutable.CalculateCellSize();
        Check(changed.X == 2 && changed.Y == 19, "Width side effect occurs before Height evaluation");
        cases++;
        var fail = new Dimensions { FailWidth = true };
        Throws<ProbeFailure>(() => fail.CalculateCellSize(), "Width exception propagates");
        Check(string.Join(",", fail.Log) == "Width", "Width failure skips Height");
        cases++;
    }

    private static void Discard()
    {
        foreach (bool undiscardable in new[] { false, true })
        foreach (bool spawned in new[] { false, true })
        foreach (int? limit in new int?[] { null, 0, -1, int.MinValue, int.MaxValue })
        {
            var item = new DiscardOverride
            {
                UndiscardableValue = undiscardable,
                SpawnedValue = spawned,
                Limit = limit,
            };
            bool expected =
                undiscardable ? true
                : spawned ? false
                : limit.HasValue;
            Check(item.LimitedDiscard == expected, "discard branch truth table");
            string calls =
                undiscardable ? "Undiscardable"
                : spawned ? "Undiscardable,SpawnedInSession"
                : "Undiscardable,SpawnedInSession,DiscardLimit";
            Check(string.Join(",", item.Log) == calls, "discard short circuit and virtual call order");
            cases++;
        }
        foreach (string failure in new[] { "Undiscardable", "SpawnedInSession", "DiscardLimit" })
        {
            var item = new DiscardOverride { Failure = failure };
            Throws<ProbeFailure>(() => _ = item.LimitedDiscard, "discard getter exception propagates");
            string expected =
                failure == "Undiscardable" ? "Undiscardable"
                : failure == "SpawnedInSession" ? "Undiscardable,SpawnedInSession"
                : "Undiscardable,SpawnedInSession,DiscardLimit";
            Check(string.Join(",", item.Log) == expected, "exception skips later virtual getters");
            cases++;
        }
    }

    private static void Ammunition()
    {
        var values = new List<int>
        {
            int.MinValue,
            int.MinValue + 1,
            -10001,
            -101,
            -100,
            -1,
            0,
            1,
            2,
            99,
            100,
            101,
            16777217,
            int.MaxValue - 100,
            int.MaxValue - 99,
            int.MaxValue,
        };
        uint random = 0x19770321;
        for (int i = 0; i < 512; i++)
        {
            random = unchecked(random * 1664525u + 1013904223u);
            values.Add(unchecked((int)random));
        }
        foreach (int value in values)
        {
            // Model the native 32-bit register arithmetic using a 64-bit mask,
            // separately from the authored unchecked C# expression.
            int converted;
            float expected;
            if (value > 0)
            {
                converted = unchecked((int)(((long)value + 100L) & 0xFFFFFFFFL));
                expected = 100f / (float)converted;
            }
            else
            {
                converted = unchecked((int)((0L - (long)value) & 0xFFFFFFFFL));
                float absoluteSingle = (float)converted;
                float sum = absoluteSingle + 100f;
                expected = sum / 100f;
            }
            var ammo = new AmmoTemplate { ammoAccr = value, ArmorDamage = ~value };
            SameFloat(ammo.AmmoFactor, expected, "ammo accuracy native wrapping/conversion/division");
            SameFloat(ammo.ArmorDamagePortion, (float)(~value) / 100f, "armor damage uses independent signed field");
            Check(ammo.ammoAccr == value && ammo.ArmorDamage == ~value, "ammo getters do not mutate fields");
            cases++;
        }
        Check(new AmmoTemplate { ammoAccr = int.MinValue }.AmmoFactor < 0f, "int.MinValue does not call throwing Math.Abs(int)");
        Check(new AmmoTemplate { ammoAccr = int.MaxValue }.AmmoFactor < 0f, "positive addition overflow remains native signed int32");
    }

    private sealed class ProbeFailure : Exception { }

    private sealed class WeightOverride : Item
    {
        public float Value;
        public int Calls;
        public bool ChangeCount,
            Fail;
        protected override float Weight
        {
            get
            {
                Calls++;
                if (Fail)
                    throw new ProbeFailure();
                if (ChangeCount)
                    StackObjectsCount = 3;
                return Value;
            }
        }
    }

    private sealed class TemplateOverride : Item
    {
        private readonly ItemTemplate value;
        public int Calls;

        public TemplateOverride(ItemTemplate value)
        {
            this.value = value;
        }

        public override ItemTemplate Template
        {
            get
            {
                Calls++;
                return value;
            }
        }
    }

    private sealed class Dimensions : Item
    {
        public int X,
            Y;
        public bool ChangeHeight,
            FailWidth;
        public readonly List<string> Log = new();
        public override int Width
        {
            get
            {
                Log.Add("Width");
                if (FailWidth)
                    throw new ProbeFailure();
                if (ChangeHeight)
                    Y = 19;
                return X;
            }
        }
        public override int Height
        {
            get
            {
                Log.Add("Height");
                return Y;
            }
        }
    }

    private sealed class CellOverride : Item
    {
        private readonly int x,
            y;
        public int Calls;

        public CellOverride(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public override IntVec2 CalculateCellSize()
        {
            Calls++;
            return new IntVec2(x, y);
        }
    }

    private sealed class DiscardOverride : Item
    {
        public bool UndiscardableValue,
            SpawnedValue;
        public int? Limit;
        public string Failure;
        public readonly List<string> Log = new();

        private void Visit(string name)
        {
            Log.Add(name);
            if (Failure == name)
                throw new ProbeFailure();
        }

        public override bool Undiscardable
        {
            get
            {
                Visit("Undiscardable");
                return UndiscardableValue;
            }
        }
        public override bool SpawnedInSession
        {
            get
            {
                Visit("SpawnedInSession");
                return SpawnedValue;
            }
        }
        public override int? DiscardLimit
        {
            get
            {
                Visit("DiscardLimit");
                return Limit;
            }
        }
    }
}
