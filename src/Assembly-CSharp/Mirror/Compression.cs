// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Mirror;

[Token(Token = "0x20013BB")]
public static class Compression
{
    [Token(Token = "0x40078B3")]
    private const float QuaternionMinRange = -0.707107f;

    [Token(Token = "0x40078B4")]
    private const float QuaternionMaxRange = 0.707107f;

    [Token(Token = "0x40078B5")]
    private const ushort TenBitsMax = 1023;

    [Token(Token = "0x6007FEF")]
    [Address(RVA = "0x2328BF0", Offset = "0x23275F0", VA = "0x182328BF0")]
    public static bool ScaleToLong(float value, float precision, out long result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FEF token=0x6007FEF RVA=0x2328BF0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007FF0")]
    [Address(RVA = "0x2328D30", Offset = "0x2327730", VA = "0x182328D30")]
    public static bool ScaleToLong(Vector3 value, float precision, out long x, out long y, out long z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FF0 token=0x6007FF0 RVA=0x2328D30");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007FF1")]
    [Address(RVA = "0x2328DB0", Offset = "0x23277B0", VA = "0x182328DB0")]
    public static bool ScaleToLong(Vector3 value, float precision, out Vector3Long quantized)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FF1 token=0x6007FF1 RVA=0x2328DB0");
    }

    [Token(Token = "0x6007FF2")]
    [Address(RVA = "0x2328EA0", Offset = "0x23278A0", VA = "0x182328EA0")]
    public static float ScaleToFloat(long value, float precision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FF2 token=0x6007FF2 RVA=0x2328EA0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007FF3")]
    [Address(RVA = "0x2328F20", Offset = "0x2327920", VA = "0x182328F20")]
    public static Vector3 ScaleToFloat(long x, long y, long z, float precision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FF3 token=0x6007FF3 RVA=0x2328F20");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007FF4")]
    [Address(RVA = "0x2328FA0", Offset = "0x23279A0", VA = "0x182328FA0")]
    public static Vector3 ScaleToFloat(Vector3Long value, float precision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FF4 token=0x6007FF4 RVA=0x2328FA0");
    }

    [Token(Token = "0x6007FF5")]
    [Address(RVA = "0x2329030", Offset = "0x2327A30", VA = "0x182329030")]
    public static ushort ScaleFloatToUShort(float value, float minValue, float maxValue, ushort minTarget, ushort maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FF5 token=0x6007FF5 RVA=0x2329030");
    }

    [Token(Token = "0x6007FF6")]
    [Address(RVA = "0x2329060", Offset = "0x2327A60", VA = "0x182329060")]
    public static float ScaleUShortToFloat(ushort value, ushort minValue, ushort maxValue, float minTarget, float maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FF6 token=0x6007FF6 RVA=0x2329060");
    }

    [Token(Token = "0x6007FF7")]
    [Address(RVA = "0x23290A0", Offset = "0x2327AA0", VA = "0x1823290A0")]
    public static int LargestAbsoluteComponentIndex(Vector4 value, out float largestAbs, out Vector3 withoutLargest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FF7 token=0x6007FF7 RVA=0x23290A0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007FF8")]
    [Address(RVA = "0x2329170", Offset = "0x2327B70", VA = "0x182329170")]
    private static float QuaternionElement(Quaternion q, int element)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FF8 token=0x6007FF8 RVA=0x2329170");
    }

    [Token(Token = "0x6007FF9")]
    [Address(RVA = "0x23291A0", Offset = "0x2327BA0", VA = "0x1823291A0")]
    public static uint CompressQuaternion(Quaternion q)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FF9 token=0x6007FF9 RVA=0x23291A0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007FFA")]
    [Address(RVA = "0x2329330", Offset = "0x2327D30", VA = "0x182329330")]
    private static Quaternion QuaternionNormalizeSafe(Quaternion value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FFA token=0x6007FFA RVA=0x2329330");
    }

    [Token(Token = "0x6007FFB")]
    [Address(RVA = "0x23293D0", Offset = "0x2327DD0", VA = "0x1823293D0")]
    public static Quaternion DecompressQuaternion(uint data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FFB token=0x6007FFB RVA=0x23293D0");
    }

    [Token(Token = "0x6007FFC")]
    [Address(RVA = "0x2329580", Offset = "0x2327F80", VA = "0x182329580")]
    public static void CompressVarUInt(NetworkWriter writer, ulong value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FFC token=0x6007FFC RVA=0x2329580");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007FFD")]
    [Address(RVA = "0x23298B0", Offset = "0x23282B0", VA = "0x1823298B0")]
    public static void CompressVarInt(NetworkWriter writer, long i)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FFD token=0x6007FFD RVA=0x23298B0");
    }

    [Token(Token = "0x6007FFE")]
    [Address(RVA = "0x23298D0", Offset = "0x23282D0", VA = "0x1823298D0")]
    public static ulong DecompressVarUInt(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FFE token=0x6007FFE RVA=0x23298D0");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Token(Token = "0x6007FFF")]
    [Address(RVA = "0x2329BE0", Offset = "0x23285E0", VA = "0x182329BE0")]
    public static long DecompressVarInt(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007FFF token=0x6007FFF RVA=0x2329BE0");
    }

    [Token(Token = "0x6008000")]
    [Address(RVA = "0x2329C00", Offset = "0x2328600", VA = "0x182329C00")]
    public static short ScaleFloatToShort(float value, float minValue, float maxValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008000 token=0x6008000 RVA=0x2329C00");
    }

    [Token(Token = "0x6008001")]
    [Address(RVA = "0x2329C40", Offset = "0x2328640", VA = "0x182329C40")]
    public static short ScaleFloatToShort(float value, float minValue, float maxValue, short minTarget, short maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008001 token=0x6008001 RVA=0x2329C40");
    }

    [Token(Token = "0x6008002")]
    [Address(RVA = "0x2329C80", Offset = "0x2328680", VA = "0x182329C80")]
    public static float ScaleShortToFloat(short value, float minTarget, float maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008002 token=0x6008002 RVA=0x2329C80");
    }

    [Token(Token = "0x6008003")]
    [Address(RVA = "0x2329CB0", Offset = "0x23286B0", VA = "0x182329CB0")]
    public static float ScaleShortToFloat(short value, short minValue, short maxValue, float minTarget, float maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008003 token=0x6008003 RVA=0x2329CB0");
    }

    [Token(Token = "0x6008004")]
    [Address(RVA = "0x2329D00", Offset = "0x2328700", VA = "0x182329D00")]
    public static byte ScaleFloatToByte(float value, float minValue, float maxValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008004 token=0x6008004 RVA=0x2329D00");
    }

    [Token(Token = "0x6008005")]
    [Address(RVA = "0x2329D30", Offset = "0x2328730", VA = "0x182329D30")]
    public static byte ScaleFloatToByte(float value, float minValue, float maxValue, byte minTarget, byte maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008005 token=0x6008005 RVA=0x2329D30");
    }

    [Token(Token = "0x6008006")]
    [Address(RVA = "0x2329D70", Offset = "0x2328770", VA = "0x182329D70")]
    public static float ScaleByteToFloat(byte value, float minTarget, float maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008006 token=0x6008006 RVA=0x2329D70");
    }

    [Token(Token = "0x6008007")]
    [Address(RVA = "0x2329D90", Offset = "0x2328790", VA = "0x182329D90")]
    public static float ScaleByteToFloat(byte value, byte minValue, byte maxValue, float minTarget, float maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008007 token=0x6008007 RVA=0x2329D90");
    }

    [Token(Token = "0x6008008")]
    [Address(RVA = "0x2329DE0", Offset = "0x23287E0", VA = "0x182329DE0")]
    public static byte ScaleIntToByte(int value, int minValue, int maxValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008008 token=0x6008008 RVA=0x2329DE0");
    }

    [Token(Token = "0x6008009")]
    [Address(RVA = "0x2329E20", Offset = "0x2328820", VA = "0x182329E20")]
    public static byte ScaleIntToByte(int value, int minValue, int maxValue, byte minTarget, byte maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008009 token=0x6008009 RVA=0x2329E20");
    }

    [Token(Token = "0x600800A")]
    [Address(RVA = "0x2329E70", Offset = "0x2328870", VA = "0x182329E70")]
    public static int ScaleByteToInt(byte value, int minTarget, int maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600800A token=0x600800A RVA=0x2329E70");
    }

    [Token(Token = "0x600800B")]
    [Address(RVA = "0x2329EB0", Offset = "0x23288B0", VA = "0x182329EB0")]
    public static int ScaleByteToInt(byte value, byte minValue, byte maxValue, int minTarget, int maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600800B token=0x600800B RVA=0x2329EB0");
    }

    [Token(Token = "0x600800C")]
    [Address(RVA = "0x2329F10", Offset = "0x2328910", VA = "0x182329F10")]
    public static Vector3Short ScaleToVector3Short(Vector3 value, float minValue, float maxValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600800C token=0x600800C RVA=0x2329F10");
    }

    [Token(Token = "0x600800D")]
    [Address(RVA = "0x2329FE0", Offset = "0x23289E0", VA = "0x182329FE0")]
    public static Vector3Short ScaleToVector3Short(Vector3 value, float minValue, float maxValue, short minTarget, short maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600800D token=0x600800D RVA=0x2329FE0");
    }

    [Token(Token = "0x600800E")]
    [Address(RVA = "0x232A0C0", Offset = "0x2328AC0", VA = "0x18232A0C0")]
    public static Vector3 ScaleFromVector3Short(Vector3Short value, float minTarget, float maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600800E token=0x600800E RVA=0x232A0C0");
    }

    [Token(Token = "0x600800F")]
    [Address(RVA = "0x232A170", Offset = "0x2328B70", VA = "0x18232A170")]
    public static Vector3 ScaleFromVector3Short(Vector3Short value, short minValue, short maxValue, float minTarget, float maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600800F token=0x600800F RVA=0x232A170");
    }

    [Token(Token = "0x6008010")]
    [Address(RVA = "0x232A270", Offset = "0x2328C70", VA = "0x18232A270")]
    public static Vector3Byte ScaleToVector3Byte(Vector3 value, float minValue, float maxValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008010 token=0x6008010 RVA=0x232A270");
    }

    [Token(Token = "0x6008011")]
    [Address(RVA = "0x232A330", Offset = "0x2328D30", VA = "0x18232A330")]
    public static Vector3Byte ScaleToVector3Byte(Vector3 value, float minValue, float maxValue, byte minTarget, byte maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008011 token=0x6008011 RVA=0x232A330");
    }

    [Token(Token = "0x6008012")]
    [Address(RVA = "0x232A410", Offset = "0x2328E10", VA = "0x18232A410")]
    public static Vector3 ScaleFromVector3Byte(Vector3Byte value, float minTarget, float maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008012 token=0x6008012 RVA=0x232A410");
    }

    [Token(Token = "0x6008013")]
    [Address(RVA = "0x232A4B0", Offset = "0x2328EB0", VA = "0x18232A4B0")]
    public static Vector3 ScaleFromVector3Byte(Vector3Byte value, byte minValue, byte maxValue, float minTarget, float maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008013 token=0x6008013 RVA=0x232A4B0");
    }

    [Token(Token = "0x6008014")]
    [Address(RVA = "0x232A5D0", Offset = "0x2328FD0", VA = "0x18232A5D0")]
    public static Vector2Short ScaleToVector2Short(Vector2 value, float minValue, float maxValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008014 token=0x6008014 RVA=0x232A5D0");
    }

    [Token(Token = "0x6008015")]
    [Address(RVA = "0x232A660", Offset = "0x2329060", VA = "0x18232A660")]
    public static Vector2Short ScaleToVector2Short(Vector2 value, float minValue, float maxValue, short minTarget, short maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008015 token=0x6008015 RVA=0x232A660");
    }

    [Token(Token = "0x6008016")]
    [Address(RVA = "0x232A700", Offset = "0x2329100", VA = "0x18232A700")]
    public static Vector2 ScaleFromVector2Short(Vector2Short value, short minTarget, short maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008016 token=0x6008016 RVA=0x232A700");
    }

    [Token(Token = "0x6008017")]
    [Address(RVA = "0x232A7A0", Offset = "0x23291A0", VA = "0x18232A7A0")]
    public static Vector2 ScaleFromVector2Short(Vector2Short value, short minValue, short maxValue, float minTarget, float maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008017 token=0x6008017 RVA=0x232A7A0");
    }

    [Token(Token = "0x6008018")]
    [Address(RVA = "0x232A850", Offset = "0x2329250", VA = "0x18232A850")]
    public static Vector2Byte ScaleToVector2Byte(Vector2 value, float minValue, float maxValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008018 token=0x6008018 RVA=0x232A850");
    }

    [Token(Token = "0x6008019")]
    [Address(RVA = "0x232A8D0", Offset = "0x23292D0", VA = "0x18232A8D0")]
    public static Vector2Byte ScaleToVector2Byte(Vector2 value, float minValue, float maxValue, byte minTarget, byte maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008019 token=0x6008019 RVA=0x232A8D0");
    }

    [Token(Token = "0x600801A")]
    [Address(RVA = "0x232A970", Offset = "0x2329370", VA = "0x18232A970")]
    public static Vector2 ScaleFromVector2Byte(Vector2Byte value, float minTarget, float maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600801A token=0x600801A RVA=0x232A970");
    }

    [Token(Token = "0x600801B")]
    [Address(RVA = "0x232A9C0", Offset = "0x23293C0", VA = "0x18232A9C0")]
    public static Vector2 ScaleFromVector2Byte(Vector2Byte value, byte minValue, byte maxValue, float minTarget, float maxTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600801B token=0x600801B RVA=0x232A9C0");
    }

    [Token(Token = "0x600801C")]
    [Address(RVA = "0x232AA60", Offset = "0x2329460", VA = "0x18232AA60")]
    public static void AttachToMask(ref byte mask, byte index, bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600801C token=0x600801C RVA=0x232AA60");
    }

    [Token(Token = "0x600801D")]
    [Address(RVA = "0x232AA80", Offset = "0x2329480", VA = "0x18232AA80")]
    public static bool AttachedToMask(byte mask, byte index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600801D token=0x600801D RVA=0x232AA80");
    }
}
