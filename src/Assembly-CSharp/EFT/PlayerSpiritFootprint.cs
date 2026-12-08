// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001C0E")]
public struct PlayerSpiritFootprint : IDisposable
{
    [Token(Token = "0x400A400")]
    [FieldOffset(Offset = "0x0")]
    public ulong frameIndex;

    [Token(Token = "0x400A401")]
    [FieldOffset(Offset = "0x8")]
    public AnimatorFootprint bodyAnimator;

    [Token(Token = "0x400A402")]
    [FieldOffset(Offset = "0x10")]
    public AnimatorFootprint armsAnimator;

    [Token(Token = "0x400A403")]
    [FieldOffset(Offset = "0x18")]
    public CharacterControllerFootprint characterController;

    [Token(Token = "0x400A404")]
    [FieldOffset(Offset = "0x44")]
    public Vector3 position;

    [Token(Token = "0x400A405")]
    [FieldOffset(Offset = "0x50")]
    public Quaternion rotation;

    [Token(Token = "0x400A406")]
    [FieldOffset(Offset = "0x60")]
    public Vector3 animatedPosition;

    [Token(Token = "0x400A407")]
    [FieldOffset(Offset = "0x6C")]
    public Quaternion animatedRotation;

    [Token(Token = "0x400A408")]
    [FieldOffset(Offset = "0x7C")]
    public Vector2 lookRotation;

    [Token(Token = "0x400A409")]
    [FieldOffset(Offset = "0x84")]
    public Vector2 previousLookRotation;

    [Token(Token = "0x600BACB")]
    [Address(RVA = "0x8E2900", Offset = "0x8E1300", VA = "0x1808E2900")]
    public static PlayerSpiritFootprint Create(
        IAnimator bodyAnimator,
        IAnimator armsAnimator,
        ICharacterController characterController,
        Vector3 position,
        Quaternion rotation,
        Vector3 animatedPosition,
        Quaternion animatedRotation,
        Vector2 lookRotation,
        Vector2 previousLookRotation
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BACB token=0x600BACB RVA=0x8E2900");
    }

    [Token(Token = "0x600BACC")]
    [Address(RVA = "0x8E2BA0", Offset = "0x8E15A0", VA = "0x1808E2BA0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BACC token=0x600BACC RVA=0x8E2BA0");
    }
}
