// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Diz.Binding;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000BE4")]
public interface IResourceIcon
{
    [Token(Token = "0x17000D07")]
    int Hash
    {
        [Token(Token = "0x6005481")]
        get;
    }

    [Token(Token = "0x17000D08")]
    Sprite Sprite
    {
        [Token(Token = "0x6005483")]
        get;
        [Token(Token = "0x6005482")]
        set;
    }

    [Token(Token = "0x17000D09")]
    IBindableEvent Changed
    {
        [Token(Token = "0x6005484")]
        get;
    }

    [Token(Token = "0x6005485")]
    void NotifyChanged();
}
