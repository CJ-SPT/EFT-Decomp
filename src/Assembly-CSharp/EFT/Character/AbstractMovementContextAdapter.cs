// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.WeaponMounting;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Character;

[Token(Token = "0x2002472")]
public abstract class AbstractMovementContextAdapter : IMovementContextAdapter, IDisposable
{
    [Token(Token = "0x17002145")]
    public abstract EMountSideDirection MountSideDirection
    {
        [Token(Token = "0x600E623")]
        get;
    }

    [Token(Token = "0x17002146")]
    public abstract Vector3 MountingPoint
    {
        [Token(Token = "0x600E624")]
        get;
    }

    [Token(Token = "0x1400029F")]
    public abstract event Action<EPlayerState, EPlayerState> StateChanged;

    [Token(Token = "0x140002A0")]
    public abstract event Action<float> EnterMountedState;

    [Token(Token = "0x140002A1")]
    public abstract event Action<float> ExitMountedState;

    [Token(Token = "0x600E625")]
    protected abstract void StateChangedHandler(EPlayerState previousState, EPlayerState nextState);

    [Token(Token = "0x600E626")]
    protected abstract void EnterMountedStateHandler(float timeToMount);

    [Token(Token = "0x600E627")]
    protected abstract void ExitMountedStateHandler(float timeToUnmount);

    [Token(Token = "0x600E628")]
    public abstract void Dispose();

    [Token(Token = "0x600E629")]
    [Address(RVA = "0xCCF6E0", Offset = "0xCCE0E0", VA = "0x180CCF6E0", Slot = "1")]
    ~AbstractMovementContextAdapter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E629 token=0x600E629 RVA=0xCCF6E0");
    }

    [Token(Token = "0x600E62A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected AbstractMovementContextAdapter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E62A token=0x600E62A RVA=0x6C2000");
    }
}
