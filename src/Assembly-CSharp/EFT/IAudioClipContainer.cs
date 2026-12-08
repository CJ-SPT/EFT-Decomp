// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001F05")]
public interface IAudioClipContainer
{
    [Token(Token = "0x17001D2E")]
    bool IsValid
    {
        [Token(Token = "0x600C819")]
        get;
    }

    [Token(Token = "0x600C81A")]
    AudioClip GetClip();

    [Token(Token = "0x600C81B")]
    float GetVolume();

    [Token(Token = "0x600C81C")]
    int GetMaxDistance();
}
