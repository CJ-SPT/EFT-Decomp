using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Unity.Mathematics;
using UnityEngine;
using static RenderStackStructure.Volumes.VolumeZoneGeometry;

internal static class Program
{
    private static int checks;
    private static readonly Func<float4x4, float3> Scale = typeof(RenderStackStructure.Volumes.VolumeZoneGeometry)
        .GetMethod("GetScale", BindingFlags.NonPublic | BindingFlags.Static)
        .CreateDelegate<Func<float4x4, float3>>();
    private static readonly Func<float4x4, float3, bool> Orthogonal = typeof(RenderStackStructure.Volumes.VolumeZoneGeometry)
        .GetMethod("IsOrthogonal", BindingFlags.NonPublic | BindingFlags.Static)
        .CreateDelegate<Func<float4x4, float3, bool>>();
    private static readonly Func<float4x4, float, float, float3, Error> SuppliedError =
        typeof(RenderStackStructure.Volumes.VolumeZoneGeometry)
            .GetMethod("GetError", BindingFlags.NonPublic | BindingFlags.Static)
            .CreateDelegate<Func<float4x4, float, float, float3, Error>>();

    private static void Check(bool condition, string message)
    {
        checks++;
        if (!condition)
            throw new Exception(message);
    }

    private static void Bits(float actual, float expected, string message)
    {
        Check(BitConverter.SingleToInt32Bits(actual) == BitConverter.SingleToInt32Bits(expected), message + $": {actual} != {expected}");
    }

    private static void Near(float actual, float expected, string message)
    {
        Check(
            float.IsNaN(expected) ? float.IsNaN(actual)
                : float.IsInfinity(expected) ? actual == expected
                : MathF.Abs(actual - expected) <= 0.00002f * MathF.Max(1f, MathF.Abs(expected)),
            message + $": {actual} != {expected}"
        );
    }

    private static void Vector(float3 actual, float3 expected, string message)
    {
        Near(actual.x, expected.x, message + ".x");
        Near(actual.y, expected.y, message + ".y");
        Near(actual.z, expected.z, message + ".z");
    }

    private static void Copied<T>(T actual, T expected, string message)
        where T : unmanaged
    {
        Check(
            MemoryMarshal
                .AsBytes(MemoryMarshal.CreateReadOnlySpan(ref actual, 1))
                .SequenceEqual(MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref expected, 1))),
            message
        );
    }

    // Test setup uses only the public data fields present in the client API.
    private static Matrix4x4 AsMatrix(float4x4 value)
    {
        return new Matrix4x4
        {
            m00 = value.c0.x,
            m10 = value.c0.y,
            m20 = value.c0.z,
            m30 = value.c0.w,
            m01 = value.c1.x,
            m11 = value.c1.y,
            m21 = value.c1.z,
            m31 = value.c1.w,
            m02 = value.c2.x,
            m12 = value.c2.y,
            m22 = value.c2.z,
            m32 = value.c2.w,
            m03 = value.c3.x,
            m13 = value.c3.y,
            m23 = value.c3.z,
            m33 = value.c3.w,
        };
    }

    private static void SetComponent(ref float4 value, int index, float component)
    {
        switch (index)
        {
            case 0:
                value.x = component;
                break;
            case 1:
                value.y = component;
                break;
            case 2:
                value.z = component;
                break;
            case 3:
                value.w = component;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(index));
        }
    }

    private static float4x4 Diagonal(float x, float y, float z)
    {
        return new float4x4(new float4(x, 0f, 0f, 0f), new float4(0f, y, 0f, 0f), new float4(0f, 0f, z, 0f), new float4(0f, 0f, 0f, 1f));
    }

    private static void Errors()
    {
        float4x4 identity = float4x4.identity;
        Check(GetError(AsMatrix(identity), 1f) == Error.None, "identity valid");
        foreach (float blend in new[] { -1f, 0f, 1f, float.NaN, float.PositiveInfinity, float.NegativeInfinity })
        {
            Check(GetError(AsMatrix(Diagonal(0f, 1f, 1f)), blend) == Error.DegenerateTransform, "zero determinant wins for every blend");
            Check(!TryCreate(Diagonal(0f, 1f, 1f), identity, blend, 1f, 1f, out Data data, out Error error), "degenerate TryCreate fails");
            Check(error == Error.DegenerateTransform, "degenerate error returned");
            Copied(data, default, "failed TryCreate clears entire data");
        }
        float4x4 shear = identity;
        shear.c1.x = 0.2f;
        foreach (float blend in new[] { -1f, -0f, float.NaN, float.NegativeInfinity })
        {
            Check(GetError(AsMatrix(shear), blend) == Error.None, "nonpositive/NaN blend skips shear rejection");
        }
        Check(GetError(AsMatrix(shear), 1f) == Error.ShearedTransform, "positive blend rejects shear");
        Check(GetError(AsMatrix(shear), float.PositiveInfinity) == Error.ShearedTransform, "infinite positive blend still checks shear");
        Check(!TryCreate(shear, identity, 0.1f, 1f, 1f, out Data failed, out Error shearError), "sheared TryCreate fails");
        Copied(failed, default, "sheared TryCreate leaves data zero");
        Check(shearError == Error.ShearedTransform, "shear error returned");
        Check(GetError(AsMatrix(Diagonal(-2f, 3f, 4f)), 1f) == Error.None, "reflection valid");
        Check(SuppliedError(identity, 1f, -0f, new float3(1f)) == Error.DegenerateTransform, "negative zero determinant rejected");
        Check(SuppliedError(identity, 1f, float.Epsilon, new float3(1f)) == Error.None, "no determinant epsilon threshold");
        Check(SuppliedError(identity, 0f, float.NaN, new float3(1f)) == Error.None, "NaN determinant does not compare equal to zero");
        Check(
            SuppliedError(identity, 1f, float.NaN, new float3(1f)) == Error.None,
            "valid axes accepted even with supplied NaN determinant"
        );
        float4x4 tiny = Diagonal(1f, 1f, float.Epsilon);
        Check(GetError(AsMatrix(tiny), 0f) == Error.None, "subnormal determinant not treated as zero");
        Check(GetError(AsMatrix(tiny), 1f) == Error.ShearedTransform, "scale underflow fails normalized-axis test");
        float4x4 nan = identity;
        nan.c0.x = float.NaN;
        Check(GetError(AsMatrix(nan), 0f) == Error.None, "nonfinite determinant accepted when shear is skipped");
        Check(GetError(AsMatrix(nan), 1f) == Error.ShearedTransform, "NaN dot products fail ordered shear comparisons");
        Check(Orthogonal(identity, new float3(1f)), "orthogonal axes accepted");
        foreach (float threshold in new[] { -0.001f, 0.001f })
        {
            float4x4 boundary = identity;
            boundary.c1.x = threshold;
            Check(Orthogonal(boundary, new float3(1f)), "orthogonality tolerance includes exact threshold");
            boundary.c1.x = threshold > 0 ? MathF.BitIncrement(threshold) : MathF.BitDecrement(threshold);
            Check(!Orthogonal(boundary, new float3(1f)), "orthogonality rejects next float outside threshold");
        }
        Check(!Orthogonal(identity, new float3(0f, 1f, 1f)), "zero supplied scale produces failed NaN dot");
        float4x4 rotated = new float4x4(
            new float4(0f, 2f, 0f, 0f),
            new float4(-3f, 0f, 0f, 0f),
            new float4(0f, 0f, 4f, 0f),
            new float4(0f, 0f, 0f, 1f)
        );
        Check(Orthogonal(rotated, new float3(2f, 3f, 4f)), "normalization handles rotated nonuniform scale");
        Vector(Scale(rotated), new float3(2f, 3f, 4f), "scale uses column XYZ lengths");
        float4x4 projective = identity;
        projective.c0.w = 500f;
        projective.c1.w = -200f;
        projective.c2.w = float.NaN;
        projective.c3 = new float4(100f, 200f, -500f, -17f);
        Vector(Scale(projective), new float3(1f), "GetScale ignores fourth coordinates and translation");
    }

    private static void Geometry()
    {
        float4x4 matrix = Diagonal(-2f, 4f, 6f);
        matrix.c3 = new float4(10f, -20f, 30f, 1f);
        float4x4 unvalidatedInverse = Diagonal(91f, -7f, 2f);
        Check(TryCreate(matrix, unvalidatedInverse, 2f, 1f, 1f, out Data data, out Error error), "valid TryCreate");
        Check(error == Error.None, "success error None");
        Vector(data.Min, new float3(7f, -24f, 25f), "world AABB minimum expanded by blend");
        Vector(data.Max, new float3(13f, -16f, 35f), "world AABB maximum expanded by blend");
        Vector(data.Scale, new float3(2f, 4f, 6f), "positive column scales retained");
        Bits(data.WorldVolume, 48f, "world volume absolute determinant");
        Bits(data.InvBlendDistanceSq, 0.25f, "inverse squared blend distance");
        Copied(data.WorldToLocal, unvalidatedInverse, "caller inverse copied without consistency validation");
        Check(data.AllOpaque == 1, "all-one opacity flag");
        Check(TryCreate(matrix, unvalidatedInverse, -10f, 1f, 1f, out data, out error), "negative blend accepted");
        Vector(data.Min, new float3(19f, -12f, 37f), "negative blend shrinks/inverts AABB minimum");
        Vector(data.Max, new float3(1f, -28f, 23f), "negative blend shrinks/inverts AABB maximum");
        Bits(data.InvBlendDistanceSq, 0f, "negative blend inverse is positive zero");
        foreach (float blend in new[] { 0f, -0f, float.NegativeInfinity, float.NaN })
        {
            Check(TryCreate(matrix, unvalidatedInverse, blend, 1f, 1f, out data, out error), "unrestricted nonpositive/NaN blend succeeds");
            Bits(data.InvBlendDistanceSq, 0f, "nonpositive/NaN blend inverse is zero");
            if (float.IsNaN(blend))
                Check(float.IsNaN(data.Min.x) && float.IsNaN(data.Max.z), "NaN blend contaminates bounds without rejection");
        }
        Check(TryCreate(matrix, unvalidatedInverse, float.Epsilon, 1f, 1f, out data, out error), "subnormal positive blend valid");
        Check(float.IsPositiveInfinity(data.InvBlendDistanceSq), "squared blend underflow produces infinite inverse");
        Check(TryCreate(matrix, unvalidatedInverse, float.MaxValue, 1f, 1f, out data, out error), "large blend valid");
        Bits(data.InvBlendDistanceSq, 0f, "squared blend overflow produces zero inverse");
        data = default;
        ref byte opacityByte = ref Unsafe.AddByteOffset(ref Unsafe.As<Data, byte>(ref data), (nint)0x8C);
        ref Error aliasedError = ref Unsafe.As<byte, Error>(ref opacityByte);
        Check(TryCreate(matrix, unvalidatedInverse, 1f, 1f, 1f, out data, out aliasedError), "aliased out parameters succeed");
        Check(data.AllOpaque == 0, "success writes error after the completed Data copy");
        float4x4 shear = float4x4.identity;
        shear.c1.x = 2f;
        shear.c2.y = -3f;
        Check(TryCreate(shear, unvalidatedInverse, 0f, 1f, 1f, out data, out error), "unblended sheared geometry valid");
        Vector(data.Min, new float3(-1.5f, -2f, -0.5f), "sheared basis contributes axis-aligned extents");
        Vector(data.Max, new float3(1.5f, 2f, 0.5f), "sheared max extents");
        float4x4 projective = float4x4.identity;
        projective.c3.w = 2f;
        Check(TryCreate(projective, unvalidatedInverse, 0f, 1f, 1f, out data, out error), "non-affine fourth row accepted");
        Bits(data.WorldVolume, 2f, "world volume uses full 4x4 determinant");
        Vector(data.Scale, new float3(1f), "scale ignores homogeneous component");
        for (int x = -4; x <= 4; x++)
        {
            if (x == 0)
                continue;
            for (int y = 1; y <= 5; y++)
            {
                float4x4 basis = Diagonal(x, y, 3f);
                basis.c3 = new float4(2f, -5f, 9f, 1f);
                Check(TryCreate(basis, unvalidatedInverse, 0.25f, 0.5f, 1f, out data, out error), "scaled translated grid valid");
                Bits(data.WorldVolume, MathF.Abs(x * y * 3f), "grid world volume");
                Check(data.AllOpaque == 0, "partial opacity flag");
                // Every transformed corner must lie within its recovered expanded world AABB.
                for (int corner = 0; corner < 8; corner++)
                {
                    float3 local = new float3(
                        (corner & 1) == 0 ? -0.5f : 0.5f,
                        (corner & 2) == 0 ? -0.5f : 0.5f,
                        (corner & 4) == 0 ? -0.5f : 0.5f
                    );
                    float3 world = math.transform(basis, local);
                    Check(math.all(world >= data.Min) && math.all(world <= data.Max), "transformed corner inside expanded AABB");
                }
            }
        }
    }

    private static void DataAndMessages()
    {
        float payload = BitConverter.Int32BitsToSingle(unchecked((int)0x7FC12345));
        float negativeZero = BitConverter.Int32BitsToSingle(unchecked((int)0x80000000));
        float4x4 inverse = new float4x4(
            new float4(payload, negativeZero, 17f, float.PositiveInfinity),
            new float4(-1f),
            new float4(2f),
            new float4(3f)
        );
        float3 min = new float3(payload, negativeZero, -5f),
            max = new float3(float.NegativeInfinity, 12f, payload),
            scale = new float3(-4f, payload, negativeZero);
        float4 bottom = new float4(negativeZero, payload, 2f, -1f),
            top = new float4(99f, -1f, payload, negativeZero);
        Data data = new Data(inverse, min, max, scale, payload, negativeZero, bottom, top);
        Copied(data.WorldToLocal, inverse, "Data matrix copy preserves all bit patterns");
        Copied(data.Min, min, "Data minimum copy preserves bit patterns");
        Copied(data.Max, max, "Data maximum copy preserves bit patterns");
        Copied(data.Scale, scale, "Data scale copy preserves bit patterns");
        Bits(data.WorldVolume, payload, "Data volume copy preserves NaN payload");
        Bits(data.InvBlendDistanceSq, negativeZero, "Data inverse blend copy preserves negative zero");
        Copied(data.BottomOpacity, bottom, "bottom opacity bit copy");
        Copied(data.TopOpacity, top, "top opacity bit copy");
        Check(data.AllOpaque == 0, "non-one opacities not opaque");
        Check(new Data(default, default, default, default, 0f, 0f, 1f, 1f).AllOpaque == 1, "exact eight ones opaque");
        foreach (float changed in new[] { 0f, -0f, -1f, MathF.BitDecrement(1f), MathF.BitIncrement(1f), float.NaN, float.PositiveInfinity })
        {
            for (int lane = 0; lane < 8; lane++)
            {
                bottom = new float4(1f);
                top = new float4(1f);
                if (lane < 4)
                    SetComponent(ref bottom, lane, changed);
                else
                    SetComponent(ref top, lane - 4, changed);
                Check(
                    new Data(default, default, default, default, 0f, 0f, bottom, top).AllOpaque == 0,
                    "each opacity component must equal exactly one"
                );
            }
        }
        Check(Unsafe.SizeOf<Data>() == 0x90, "Data struct size");
        foreach (
            (string field, int offset) in new[]
            {
                ("WorldToLocal", 0),
                ("Min", 0x40),
                ("Max", 0x4C),
                ("Scale", 0x58),
                ("WorldVolume", 0x64),
                ("InvBlendDistanceSq", 0x68),
                ("BottomOpacity", 0x6C),
                ("TopOpacity", 0x7C),
                ("AllOpaque", 0x8C),
            }
        )
            Check(Marshal.OffsetOf<Data>(field).ToInt32() == offset, "Data managed field layout " + field);
        for (int value = 0; value < 256; value++)
        {
            string expected =
                value == 1 ? "a degenerate transform"
                : value == 2 ? "a sheared transform"
                : "invalid data";
            Check(Message((Error)value) == expected, "error message exhaustive byte value");
        }
    }

    public static void Main()
    {
        Errors();
        Geometry();
        DataAndMessages();
        Console.WriteLine($"RENDERSTACK_ZONE_GEOMETRY_OK checks={checks}");
    }
}
