// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x2000A3F")]
public interface IFaceCoverMaskEffect
{
    [Token(Token = "0x17000B57")]
    bool LastMaskNotNone
    {
        [Token(Token = "0x60048D0")]
        get;
    }

    [Token(Token = "0x17000B58")]
    bool Enabled
    {
        [Token(Token = "0x60048D1")]
        get;
        [Token(Token = "0x60048D2")]
        set;
    }

    [Token(Token = "0x17000B59")]
    bool On
    {
        [Token(Token = "0x60048D3")]
        get;
    }

    [Token(Token = "0x60048D4")]
    void SetOn(bool value);

    [Token(Token = "0x60048D5")]
    void SetMask(FaceCoverMaskComponent.EFaceCoverMask templateMask, float templateMaskSize);
}
