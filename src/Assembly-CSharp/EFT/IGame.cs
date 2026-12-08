// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x200186B")]
public interface IGame
{
    [Token(Token = "0x170017CB")]
    GameObject gameObject
    {
        [Token(Token = "0x6009B9B")]
        get;
    }

    [Token(Token = "0x170017CC")]
    GameStatus Status
    {
        [Token(Token = "0x6009B9C")]
        get;
    }

    [Token(Token = "0x170017CD")]
    GameTimer GameTimer
    {
        [Token(Token = "0x6009B9D")]
        get;
    }

    [Token(Token = "0x170017CE")]
    float PastTime
    {
        [Token(Token = "0x6009B9E")]
        get;
    }
}
