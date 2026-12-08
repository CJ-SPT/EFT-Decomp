// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.InventoryLogic;
using Il2CppDummyDll;

[Token(Token = "0x2000A4E")]
public interface IThermalVision
{
    [Token(Token = "0x17000B65")]
    bool On
    {
        [Token(Token = "0x6004910")]
        get;
    }

    [Token(Token = "0x17000B66")]
    bool Enabled
    {
        [Token(Token = "0x6004911")]
        get;
    }

    [Token(Token = "0x17000B67")]
    bool InProcessSwitching
    {
        [Token(Token = "0x6004912")]
        get;
    }

    [Token(Token = "0x6004913")]
    void StartSwitch(bool value);

    [Token(Token = "0x6004914")]
    void FastForwardSwitch();

    [Token(Token = "0x6004915")]
    void ApplyTemplate(IThermalVisionComponentTemplate template);
}
