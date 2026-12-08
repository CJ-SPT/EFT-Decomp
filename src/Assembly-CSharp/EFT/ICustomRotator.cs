// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BAA")]
public interface ICustomRotator
{
    [Token(Token = "0x17001B1E")]
    bool IsValid
    {
        [Token(Token = "0x600B53A")]
        get;
    }

    [Token(Token = "0x600B53B")]
    Quaternion GetRotation();
}
