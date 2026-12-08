// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x200071E")]
public class Crc32
{
    [Token(Token = "0x4002A95")]
    [FieldOffset(Offset = "0x10")]
    private uint _crc32;

    [Token(Token = "0x4002A96")]
    [FieldOffset(Offset = "0x0")]
    private static uint[] crc_32_tab;

    [Token(Token = "0x170008C1")]
    internal uint CheckSum
    {
        [Token(Token = "0x600346C")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x0600346C nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._crc32;
        }
        [Token(Token = "0x600346D")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        set
        {
            // Reimplemented token=0x0600346D nativeRVA=0x6C2010.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._crc32 = value;
        }
    }

    [Token(Token = "0x600346B")]
    [Address(RVA = "0x1C1E310", Offset = "0x1C1CD10", VA = "0x181C1E310")]
    private static uint UPDC32(byte octet, uint crc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600346B token=0x600346B RVA=0x1C1E310");
    }

    [Token(Token = "0x600346E")]
    [Address(RVA = "0x1C1E3A0", Offset = "0x1C1CDA0", VA = "0x181C1E3A0")]
    internal uint AddToCRC32(int c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600346E token=0x600346E RVA=0x1C1E3A0");
    }

    [Token(Token = "0x600346F")]
    [Address(RVA = "0x1C1E440", Offset = "0x1C1CE40", VA = "0x181C1E440")]
    internal uint AddToCRC32(ushort c)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600346F token=0x600346F RVA=0x1C1E440");
    }

    [Token(Token = "0x6003470")]
    [Address(RVA = "0x1C1E4E0", Offset = "0x1C1CEE0", VA = "0x181C1E4E0")]
    public static uint CRC32String(string text)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003470 token=0x6003470 RVA=0x1C1E4E0");
    }

    [Token(Token = "0x6003471")]
    [Address(RVA = "0x1C1E690", Offset = "0x1C1D090", VA = "0x181C1E690")]
    public static uint CRC32Bytes(byte[] bytes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003471 token=0x6003471 RVA=0x1C1E690");
    }

    [Token(Token = "0x6003472")]
    [Address(RVA = "0x1C1E7B0", Offset = "0x1C1D1B0", VA = "0x181C1E7B0")]
    public static uint CRC32BytesPHP(byte[] bytes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003472 token=0x6003472 RVA=0x1C1E7B0");
    }

    [Token(Token = "0x6003473")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Crc32()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003473 token=0x6003473 RVA=0x6C2000");
    }

    [Token(Token = "0x6003474")]
    [Address(RVA = "0x1C1E8D0", Offset = "0x1C1D2D0", VA = "0x181C1E8D0")]
    static Crc32()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003474 token=0x6003474 RVA=0x1C1E8D0");
    }
}
