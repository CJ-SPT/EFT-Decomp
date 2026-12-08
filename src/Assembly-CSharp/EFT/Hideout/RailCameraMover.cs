// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x20026AF")]
public class RailCameraMover : ICameraMover, IDisposable
{
    [Token(Token = "0x400D8A2")]
    [FieldOffset(Offset = "0x10")]
    private readonly RailCameraMoveSettings _moveSettings;

    [Token(Token = "0x400D8A3")]
    [FieldOffset(Offset = "0x18")]
    private readonly AnimationState _animationState;

    [Token(Token = "0x400D8A4")]
    [FieldOffset(Offset = "0x20")]
    private float _normalizedTime;

    [Token(Token = "0x400D8A5")]
    [FieldOffset(Offset = "0x24")]
    private readonly float _absStep;

    [Token(Token = "0x400D8A6")]
    [FieldOffset(Offset = "0x28")]
    private bool _edgePanSuppressed;

    [Token(Token = "0x600F26A")]
    [Address(RVA = "0xDDB460", Offset = "0xDD9E60", VA = "0x180DDB460")]
    public RailCameraMover(RailCameraMoveSettings moveSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F26A token=0x600F26A RVA=0xDDB460");
    }

    [Token(Token = "0x600F26B")]
    [Address(RVA = "0xDDB6F0", Offset = "0xDDA0F0", VA = "0x180DDB6F0", Slot = "4")]
    public void Move(Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F26B token=0x600F26B RVA=0xDDB6F0");
    }

    [Token(Token = "0x600F26C")]
    [Address(RVA = "0xDDB7F0", Offset = "0xDDA1F0", VA = "0x180DDB7F0")]
    private void MoveAside(Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F26C token=0x600F26C RVA=0xDDB7F0");
    }

    [Token(Token = "0x600F26D")]
    [Address(RVA = "0xDDB8F0", Offset = "0xDDA2F0", VA = "0x180DDB8F0", Slot = "6")]
    public void MoveAccordingMousePosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F26D token=0x600F26D RVA=0xDDB8F0");
    }

    [Token(Token = "0x600F26E")]
    [Address(RVA = "0x8D1B40", Offset = "0x8D0540", VA = "0x1808D1B40", Slot = "7")]
    public void SuppressEdgePan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F26E token=0x600F26E RVA=0x8D1B40");
    }

    [Token(Token = "0x600F26F")]
    [Address(RVA = "0xDDBB20", Offset = "0xDDA520", VA = "0x180DDBB20", Slot = "8")]
    public void SetPosition(object position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F26F token=0x600F26F RVA=0xDDBB20");
    }

    [Token(Token = "0x600F270")]
    [Address(RVA = "0xDDBB70", Offset = "0xDDA570", VA = "0x180DDBB70")]
    private void SetAnimationTime(float normalizedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F270 token=0x600F270 RVA=0xDDBB70");
    }

    [Token(Token = "0x600F271")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void Rotate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F271 token=0x600F271 RVA=0x6C2000");
    }

    [Token(Token = "0x600F272")]
    [Address(RVA = "0xDDBC10", Offset = "0xDDA610", VA = "0x180DDBC10", Slot = "9")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F272 token=0x600F272 RVA=0xDDBC10");
    }
}
