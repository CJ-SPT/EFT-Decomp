// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.WeaponMounting;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Character;

[Token(Token = "0x2002473")]
public interface IMovementContextAdapter : IDisposable
{
    [Token(Token = "0x17002147")]
    EMountSideDirection MountSideDirection
    {
        [Token(Token = "0x600E631")]
        get;
    }

    [Token(Token = "0x17002148")]
    Vector3 MountingPoint
    {
        [Token(Token = "0x600E632")]
        get;
    }

    [Token(Token = "0x140002A2")]
    event Action<EPlayerState, EPlayerState> StateChanged;

    [Token(Token = "0x140002A3")]
    event Action<float> EnterMountedState;

    [Token(Token = "0x140002A4")]
    event Action<float> ExitMountedState;
}
