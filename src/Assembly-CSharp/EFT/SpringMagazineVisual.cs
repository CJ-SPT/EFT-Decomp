// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.AssetsManager;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B96")]
public class SpringMagazineVisual : MagazineInHandsVisual
{
    [Serializable]
    [Token(Token = "0x2001B97")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A071")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A072")]
        [FieldOffset(Offset = "0x8")]
        public static Action<AmmoPoolObject> _003C_003E9__10_0;

        [Token(Token = "0x600B490")]
        [Address(RVA = "0x866EB0", Offset = "0x8658B0", VA = "0x180866EB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B490 token=0x600B490 RVA=0x866EB0");
        }

        [Token(Token = "0x600B491")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B491 token=0x600B491 RVA=0x6C2000");
        }

        [Token(Token = "0x600B492")]
        [Address(RVA = "0x866F50", Offset = "0x865950", VA = "0x180866F50")]
        internal void _003CReturnVisualPartsToPool_003Eb__10_0(AmmoPoolObject ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B492 token=0x600B492 RVA=0x866F50");
        }
    }

    [Token(Token = "0x400A06A")]
    private const float MAX_SQR_DISTANCE_TO_CAMERA_FOR_UPDATE = 100f;

    [Token(Token = "0x400A06B")]
    [FieldOffset(Offset = "0x28")]
    private AmmoActivenessData[] _cartridgesTransforms;

    [Token(Token = "0x400A06C")]
    [FieldOffset(Offset = "0x30")]
    private List<AmmoPoolObject> _ammoPoolObjects;

    [Token(Token = "0x400A06D")]
    [FieldOffset(Offset = "0x38")]
    private Animation _springAnimation;

    [Token(Token = "0x400A06E")]
    [FieldOffset(Offset = "0x40")]
    private int _prevSpringAmmoCount;

    [Token(Token = "0x400A06F")]
    [FieldOffset(Offset = "0x0")]
    private static int _evenOrNotEvenUpdateLastValue;

    [Token(Token = "0x400A070")]
    [FieldOffset(Offset = "0x44")]
    private int _evenOrNotEvenUpdate;

    [Token(Token = "0x600B485")]
    [Address(RVA = "0x8659C0", Offset = "0x8643C0", VA = "0x1808659C0", Slot = "4")]
    public override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B485 token=0x600B485 RVA=0x8659C0");
    }

    [Token(Token = "0x600B486")]
    [Address(RVA = "0x865B10", Offset = "0x864510", VA = "0x180865B10", Slot = "8")]
    protected override void CacheDataTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B486 token=0x600B486 RVA=0x865B10");
    }

    [Token(Token = "0x600B487")]
    [Address(RVA = "0x865EF0", Offset = "0x8648F0", VA = "0x180865EF0", Slot = "6")]
    protected override void InitializeVisualOnStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B487 token=0x600B487 RVA=0x865EF0");
    }

    [Token(Token = "0x600B488")]
    [Address(RVA = "0x865F80", Offset = "0x864980", VA = "0x180865F80", Slot = "7")]
    protected override void ReturnVisualPartsToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B488 token=0x600B488 RVA=0x865F80");
    }

    [Token(Token = "0x600B489")]
    [Address(RVA = "0x866140", Offset = "0x864B40", VA = "0x180866140", Slot = "5")]
    protected override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B489 token=0x600B489 RVA=0x866140");
    }

    [Token(Token = "0x600B48A")]
    [Address(RVA = "0x866280", Offset = "0x864C80", VA = "0x180866280", Slot = "9")]
    protected override void RefreshVisualParts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B48A token=0x600B48A RVA=0x866280");
    }

    [Token(Token = "0x600B48B")]
    [Address(RVA = "0x8667B0", Offset = "0x8651B0", VA = "0x1808667B0")]
    private void FillAmmoObjectsOnStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B48B token=0x600B48B RVA=0x8667B0");
    }

    [Token(Token = "0x600B48C")]
    [Address(RVA = "0x8659C0", Offset = "0x8643C0", VA = "0x1808659C0")]
    private void CheckDiff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B48C token=0x600B48C RVA=0x8659C0");
    }

    [Token(Token = "0x600B48D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void CheckSpringForRefresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B48D token=0x600B48D RVA=0x6C2000");
    }

    [Token(Token = "0x600B48E")]
    [Address(RVA = "0x866CA0", Offset = "0x8656A0", VA = "0x180866CA0")]
    private void UpdateCartridgesActiveState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B48E token=0x600B48E RVA=0x866CA0");
    }

    [Token(Token = "0x600B48F")]
    [Address(RVA = "0x866DE0", Offset = "0x8657E0", VA = "0x180866DE0")]
    public SpringMagazineVisual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B48F token=0x600B48F RVA=0x866DE0");
    }
}
