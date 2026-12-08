// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000250")]
public interface INetPoint
{
    [Token(Token = "0x17000385")]
    Vector3 Position
    {
        [Token(Token = "0x6000D2C")]
        get;
    }

    [Token(Token = "0x17000386")]
    int Id
    {
        [Token(Token = "0x6000D2D")]
        get;
    }

    [Token(Token = "0x6000D2E")]
    void AddWay(int id, INetPoint wayTo);

    [Token(Token = "0x6000D2F")]
    void ClearConnections();
}
