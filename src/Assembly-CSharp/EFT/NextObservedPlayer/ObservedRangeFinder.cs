// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.CameraControl;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002AF8")]
public class ObservedRangeFinder : IObservedUsableItem
{
    [Token(Token = "0x400ED4F")]
    [FieldOffset(Offset = "0x10")]
    private OpticSight _opticSight;

    [Token(Token = "0x400ED50")]
    [FieldOffset(Offset = "0x18")]
    private TacticalRangeFinderController _rangeFinderController;

    [Token(Token = "0x400ED51")]
    [FieldOffset(Offset = "0x20")]
    private bool _isAiming;

    [Token(Token = "0x1700287F")]
    public OpticSight OpticSight
    {
        [Token(Token = "0x6010C55")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06010C55 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._opticSight;
        }
    }

    [Token(Token = "0x6010C56")]
    [Address(RVA = "0xFBB090", Offset = "0xFB9A90", VA = "0x180FBB090", Slot = "4")]
    public void Initialize(GameObject gameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C56 token=0x6010C56 RVA=0xFBB090");
    }

    [Token(Token = "0x6010C57")]
    [Address(RVA = "0xFBB280", Offset = "0xFB9C80", VA = "0x180FBB280")]
    public void SetAiming(bool isAiming, bool firstPersonPointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C57 token=0x6010C57 RVA=0xFBB280");
    }

    [Token(Token = "0x6010C58")]
    [Address(RVA = "0xFBB280", Offset = "0xFB9C80", VA = "0x180FBB280")]
    public void UpdateForSpectating(bool isAiming, bool firstPersonPointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C58 token=0x6010C58 RVA=0xFBB280");
    }

    [Token(Token = "0x6010C59")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void UpdateData(ObservedUsableItemUpdatedData observedUsableItemUpdatedData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C59 token=0x6010C59 RVA=0x6C2000");
    }

    [Token(Token = "0x6010C5A")]
    [Address(RVA = "0xFBB2A0", Offset = "0xFB9CA0", VA = "0x180FBB2A0", Slot = "6")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C5A token=0x6010C5A RVA=0xFBB2A0");
    }

    [Token(Token = "0x6010C5B")]
    [Address(RVA = "0xFBB2B0", Offset = "0xFB9CB0", VA = "0x180FBB2B0")]
    private void ApplyAimingState(bool firstPersonPointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C5B token=0x6010C5B RVA=0xFBB2B0");
    }

    [Token(Token = "0x6010C5C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ObservedRangeFinder()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010C5C token=0x6010C5C RVA=0x6C2000");
    }
}
