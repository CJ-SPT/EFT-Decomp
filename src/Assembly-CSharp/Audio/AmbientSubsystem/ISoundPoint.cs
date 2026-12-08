// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001241")]
public interface ISoundPoint
{
    [Token(Token = "0x1700122F")]
    bool IsOccupied
    {
        [Token(Token = "0x60077C4")]
        get;
    }

    [Token(Token = "0x14000140")]
    event Action<EntityId> Occupied;

    [Token(Token = "0x14000141")]
    event Action<EntityId> Released;

    [Token(Token = "0x60077C5")]
    void Occupy();

    [Token(Token = "0x60077C6")]
    void Release();
}
