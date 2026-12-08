// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Serializable]
[Token(Token = "0x200165A")]
internal class ChartAdvancedSettings
{
    [Token(Token = "0x4008625")]
    [FieldOffset(Offset = "0x0")]
    private static ChartAdvancedSettings mInstance;

    [Token(Token = "0x4008626")]
    [FieldOffset(Offset = "0x8")]
    private static string[] FractionDigits;

    [Token(Token = "0x4008627")]
    [FieldOffset(Offset = "0x10")]
    [Range(0f, 7f)]
    public int ValueFractionDigits;

    [Token(Token = "0x4008628")]
    [FieldOffset(Offset = "0x14")]
    [Range(0f, 7f)]
    public int AxisFractionDigits;

    [Token(Token = "0x1700151C")]
    public static ChartAdvancedSettings Instance
    {
        [Token(Token = "0x6008FF9")]
        [Address(RVA = "0x249BDD0", Offset = "0x249A7D0", VA = "0x18249BDD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FF9 token=0x6008FF9 RVA=0x249BDD0"); }
    }

    [Token(Token = "0x6008FFA")]
    [Address(RVA = "0x249BF00", Offset = "0x249A900", VA = "0x18249BF00")]
    private string InnerFormat(string format, double val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FFA token=0x6008FFA RVA=0x249BF00");
    }

    [Token(Token = "0x6008FFB")]
    [Address(RVA = "0x249BFC0", Offset = "0x249A9C0", VA = "0x18249BFC0")]
    private string getFormat(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FFB token=0x6008FFB RVA=0x249BFC0");
    }

    [Token(Token = "0x6008FFC")]
    [Address(RVA = "0x249C050", Offset = "0x249AA50", VA = "0x18249C050")]
    public string FormatFractionDigits(int digits, double val)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FFC token=0x6008FFC RVA=0x249C050");
    }

    [Token(Token = "0x6008FFD")]
    [Address(RVA = "0x249C100", Offset = "0x249AB00", VA = "0x18249C100")]
    public ChartAdvancedSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FFD token=0x6008FFD RVA=0x249C100");
    }

    [Token(Token = "0x6008FFE")]
    [Address(RVA = "0x249C110", Offset = "0x249AB10", VA = "0x18249C110")]
    static ChartAdvancedSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008FFE token=0x6008FFE RVA=0x249C110");
    }
}
