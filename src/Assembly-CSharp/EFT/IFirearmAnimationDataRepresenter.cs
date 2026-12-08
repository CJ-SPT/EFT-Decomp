// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B09")]
public interface IFirearmAnimationDataRepresenter
{
    [Token(Token = "0x17001AA9")]
    Weapon Weapon
    {
        [Token(Token = "0x600B182")]
        get;
    }

    [Token(Token = "0x17001AAA")]
    float ErgonomicWeight
    {
        [Token(Token = "0x600B184")]
        get;
    }

    [Token(Token = "0x17001AAB")]
    float TotalErgonomics
    {
        [Token(Token = "0x600B185")]
        get;
    }

    [Token(Token = "0x17001AAC")]
    BifacialTransform CurrentFireport
    {
        [Token(Token = "0x600B186")]
        get;
    }

    [Token(Token = "0x17001AAD")]
    bool MouseLookControl
    {
        [Token(Token = "0x600B187")]
        get;
    }

    [Token(Token = "0x600B183")]
    void RecalculateErgonomic();
}
