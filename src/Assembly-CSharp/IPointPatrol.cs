// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20006CD")]
public interface IPointPatrol
{
    [Token(Token = "0x17000863")]
    Vector3 Position
    {
        [Token(Token = "0x6003286")]
        get;
    }

    [Token(Token = "0x17000864")]
    bool HaveLookSide
    {
        [Token(Token = "0x6003287")]
        get;
    }

    [Token(Token = "0x17000865")]
    int LookIndexes
    {
        [Token(Token = "0x6003288")]
        get;
    }

    [Token(Token = "0x6003289")]
    Vector3 LookDir(int index);

    [Token(Token = "0x600328A")]
    void SetOwner(BotOwner owner);

    [Token(Token = "0x600328B")]
    int GetOwnerId();
}
