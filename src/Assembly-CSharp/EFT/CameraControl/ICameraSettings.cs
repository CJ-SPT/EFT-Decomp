// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using JetBrains.Annotations;
using Prism.Utils;

namespace EFT.CameraControl;

[Token(Token = "0x20034BC")]
public interface ICameraSettings
{
    [Token(Token = "0x17003499")]
    [CanBeNull]
    PrismPreset PrismPresetPrefab
    {
        [Token(Token = "0x6014065")]
        get;
    }

    [Token(Token = "0x1700349A")]
    bool DisableEffects
    {
        [Token(Token = "0x6014066")]
        get;
    }
}
