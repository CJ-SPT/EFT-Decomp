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

[Token(Token = "0x2000B88")]
public class MountingStrategy : IProceduralAnimationStrategy
{
    [Token(Token = "0x2000B89")]
    private struct StoredWorldPosition
    {
        [Token(Token = "0x4004547")]
        [FieldOffset(Offset = "0x0")]
        public Transform StoredTransform;

        [Token(Token = "0x4004548")]
        [FieldOffset(Offset = "0x8")]
        public Vector3 Position;

        [Token(Token = "0x4004549")]
        [FieldOffset(Offset = "0x14")]
        public Quaternion Rotation;
    }

    [Token(Token = "0x4004546")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<StoredWorldPosition> _storedWorldPositions;

    [Token(Token = "0x60051D3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public void ApplyCameraTransformations(ProceduralWeaponAnimation pwa, float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051D3 token=0x60051D3 RVA=0x6C2000");
    }

    [Token(Token = "0x60051D4")]
    [Address(RVA = "0x1E9A090", Offset = "0x1E98A90", VA = "0x181E9A090", Slot = "8")]
    public void ApplyFovAdjustments(ProceduralWeaponAnimation pwa, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051D4 token=0x60051D4 RVA=0x1E9A090");
    }

    [Token(Token = "0x60051D5")]
    [Address(RVA = "0x1E9AE90", Offset = "0x1E99890", VA = "0x181E9AE90", Slot = "6")]
    public void ApplyTransformations(ProceduralWeaponAnimation pwa, float dt, bool overrideWeaponTransformParameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051D5 token=0x60051D5 RVA=0x1E9AE90");
    }

    [Token(Token = "0x60051D6")]
    [Address(RVA = "0x1E9AFE0", Offset = "0x1E999E0", VA = "0x181E9AFE0", Slot = "7")]
    public void LateTransformations(ProceduralWeaponAnimation pwa, float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051D6 token=0x60051D6 RVA=0x1E9AFE0");
    }

    [Token(Token = "0x60051D7")]
    [Address(RVA = "0x1E9B030", Offset = "0x1E99A30", VA = "0x181E9B030", Slot = "11")]
    public void ResetFovAdjustments(ProceduralWeaponAnimation pwa, ObservedPlayerView player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051D7 token=0x60051D7 RVA=0x1E9B030");
    }

    [Token(Token = "0x60051D8")]
    [Address(RVA = "0x1E991C0", Offset = "0x1E97BC0", VA = "0x181E991C0", Slot = "12")]
    public void OpticCalibration(ProceduralWeaponAnimation proceduralWeaponAnimation, bool calibrate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051D8 token=0x60051D8 RVA=0x1E991C0");
    }

    [Token(Token = "0x60051D9")]
    [Address(RVA = "0x1E9B510", Offset = "0x1E99F10", VA = "0x181E9B510", Slot = "5")]
    public void ProcessEffectors(ProceduralWeaponAnimation pwa, float deltaTime, int nFixedFrames = 1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051D9 token=0x60051D9 RVA=0x1E9B510");
    }

    [Token(Token = "0x60051DA")]
    [Address(RVA = "0x1E9B860", Offset = "0x1E9A260", VA = "0x181E9B860", Slot = "9")]
    public void ResetFovAdjustments(ProceduralWeaponAnimation pwa, Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051DA token=0x60051DA RVA=0x1E9B860");
    }

    [Token(Token = "0x60051DB")]
    [Address(RVA = "0x1E9BB90", Offset = "0x1E9A590", VA = "0x181E9BB90", Slot = "10")]
    public void ApplyFovAdjustments(ProceduralWeaponAnimation pwa, ObservedPlayerView player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051DB token=0x60051DB RVA=0x1E9BB90");
    }

    [Token(Token = "0x60051DC")]
    [Address(RVA = "0x1E9CA50", Offset = "0x1E9B450", VA = "0x181E9CA50", Slot = "13")]
    public float UpdatePossibleTilt(
        ProceduralWeaponAnimation proceduralWeaponAnimation,
        float smoothedCharacterMovementSpeed,
        float smoothedPoseLevel
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051DC token=0x60051DC RVA=0x1E9CA50");
    }

    [Token(Token = "0x60051DD")]
    [Address(RVA = "0x1E9CB10", Offset = "0x1E9B510", VA = "0x181E9CB10")]
    public MountingStrategy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060051DD token=0x60051DD RVA=0x1E9CB10");
    }
}
