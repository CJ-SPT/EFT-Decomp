// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DB2")]
public interface ISightComponentTemplate : IAdjustableOpticData
{
    [Token(Token = "0x17002BC3")]
    int ScopesCount
    {
        [Token(Token = "0x6011A0C")]
        get;
    }

    [Token(Token = "0x17002BC4")]
    int[] ModesCount
    {
        [Token(Token = "0x6011A0D")]
        get;
    }

    [Token(Token = "0x17002BC5")]
    float[][] Zooms
    {
        [Token(Token = "0x6011A0E")]
        get;
    }

    [Token(Token = "0x17002BC6")]
    float[][] AimSensitivity
    {
        [Token(Token = "0x6011A0F")]
        get;
    }

    [Token(Token = "0x17002BC7")]
    int[][] CalibrationDistances
    {
        [Token(Token = "0x6011A10")]
        get;
    }

    [Token(Token = "0x17002BC8")]
    string CustomAimPlane
    {
        [Token(Token = "0x6011A11")]
        get;
    }
}
