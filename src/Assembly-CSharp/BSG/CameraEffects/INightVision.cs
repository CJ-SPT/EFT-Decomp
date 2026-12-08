// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace BSG.CameraEffects;

[Token(Token = "0x20012F1")]
public interface INightVision
{
    [Token(Token = "0x1700127C")]
    bool InProcessSwitching
    {
        [Token(Token = "0x6007AE7")]
        get;
    }

    [Token(Token = "0x1700127D")]
    bool On
    {
        [Token(Token = "0x6007AE8")]
        get;
    }

    [Token(Token = "0x1700127E")]
    bool Enabled
    {
        [Token(Token = "0x6007AE9")]
        get;
    }

    [Token(Token = "0x6007AEA")]
    void FastForwardSwitch();

    [Token(Token = "0x6007AEB")]
    void StartSwitch(bool value);

    [Token(Token = "0x6007AEC")]
    void ApplyTemplate(INightVisionComponentTemplate template);
}
