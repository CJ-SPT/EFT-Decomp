// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20008AD")]
public interface IPhysicsTrigger
{
    [Token(Token = "0x170009DB")]
    bool enabled
    {
        [Token(Token = "0x6003D38")]
        get;
        [Token(Token = "0x6003D39")]
        set;
    }

    [Token(Token = "0x170009DC")]
    string Description
    {
        [Token(Token = "0x6003D3A")]
        get;
    }

    [Token(Token = "0x6003D36")]
    void OnTriggerEnter(Collider collider);

    [Token(Token = "0x6003D37")]
    void OnTriggerExit(Collider collider);
}
