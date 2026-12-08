// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Animations;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B84")]
public class FirstPersonStrategy : IProceduralAnimationStrategy
{
    [Token(Token = "0x2000B85")]
    private struct StoredWorldPosition
    {
        [Token(Token = "0x4004543")]
        [FieldOffset(Offset = "0x0")]
        public Transform StoredTransform;

        [Token(Token = "0x4004544")]
        [FieldOffset(Offset = "0x8")]
        public Vector3 Position;

        [Token(Token = "0x4004545")]
        [FieldOffset(Offset = "0x14")]
        public Quaternion Rotation;
    }

    [Token(Token = "0x4004542")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<StoredWorldPosition> _storedWorldPositions;

    [Token(Token = "0x60051B2")]
    [Address(RVA = "0x1E96900", Offset = "0x1E95300", VA = "0x181E96900", Slot = "5")]
    public void ProcessEffectors(ProceduralWeaponAnimation pwa, float deltaTime, int nFixedFrames = 1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051B2 token=0x60051B2 RVA=0x1E96900");
    }

    [Token(Token = "0x60051B3")]
    [Address(RVA = "0x1E96D00", Offset = "0x1E95700", VA = "0x181E96D00", Slot = "6")]
    public void ApplyTransformations(ProceduralWeaponAnimation pwa, float dt, bool overrideWeaponTransformParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051B3 token=0x60051B3 RVA=0x1E96D00");
    }

    [Token(Token = "0x60051B4")]
    [Address(RVA = "0x1E96DA0", Offset = "0x1E957A0", VA = "0x181E96DA0", Slot = "4")]
    public void ApplyCameraTransformations(ProceduralWeaponAnimation pwa, float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051B4 token=0x60051B4 RVA=0x1E96DA0");
    }

    [Token(Token = "0x60051B5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void LateTransformations(ProceduralWeaponAnimation pwa, float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051B5 token=0x60051B5 RVA=0x6C2000");
    }

    [Token(Token = "0x60051B6")]
    [Address(RVA = "0x1E96DF0", Offset = "0x1E957F0", VA = "0x181E96DF0", Slot = "8")]
    public void ApplyFovAdjustments(ProceduralWeaponAnimation pwa, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051B6 token=0x60051B6 RVA=0x1E96DF0");
    }

    [Token(Token = "0x60051B7")]
    [Address(RVA = "0x1E97BE0", Offset = "0x1E965E0", VA = "0x181E97BE0", Slot = "9")]
    public void ResetFovAdjustments(ProceduralWeaponAnimation proceduralWeaponAnimation, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051B7 token=0x60051B7 RVA=0x1E97BE0");
    }

    [Token(Token = "0x60051B8")]
    [Address(RVA = "0x1E97F00", Offset = "0x1E96900", VA = "0x181E97F00", Slot = "10")]
    public void ApplyFovAdjustments(ProceduralWeaponAnimation pwa, ObservedPlayerView player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051B8 token=0x60051B8 RVA=0x1E97F00");
    }

    [Token(Token = "0x60051B9")]
    [Address(RVA = "0x1E98DA0", Offset = "0x1E977A0", VA = "0x181E98DA0", Slot = "11")]
    public void ResetFovAdjustments(ProceduralWeaponAnimation proceduralWeaponAnimation, ObservedPlayerView player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051B9 token=0x60051B9 RVA=0x1E98DA0");
    }

    [Token(Token = "0x60051BA")]
    [Address(RVA = "0x1E991C0", Offset = "0x1E97BC0", VA = "0x181E991C0", Slot = "12")]
    public void OpticCalibration(ProceduralWeaponAnimation proceduralWeaponAnimation, bool calibrate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051BA token=0x60051BA RVA=0x1E991C0");
    }

    [Token(Token = "0x60051BB")]
    [Address(RVA = "0x1E991F0", Offset = "0x1E97BF0", VA = "0x181E991F0", Slot = "13")]
    public float UpdatePossibleTilt(
        ProceduralWeaponAnimation proceduralWeaponAnimation,
        float smoothedCharacterMovementSpeed,
        float smoothedPoseLevel
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051BB token=0x60051BB RVA=0x1E991F0");
    }

    [Token(Token = "0x60051BC")]
    [Address(RVA = "0x1E992B0", Offset = "0x1E97CB0", VA = "0x181E992B0")]
    public FirstPersonStrategy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051BC token=0x60051BC RVA=0x1E992B0");
    }
}
