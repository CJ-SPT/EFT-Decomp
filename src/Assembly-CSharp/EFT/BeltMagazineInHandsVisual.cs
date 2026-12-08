// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.AssetsManager;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B91")]
public class BeltMagazineInHandsVisual : MagazineInHandsVisual
{
    [Serializable]
    [Token(Token = "0x2001B92")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400A062")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400A063")]
        [FieldOffset(Offset = "0x8")]
        public static Action<AmmoPoolObject> _003C_003E9__16_0;

        [Token(Token = "0x600B471")]
        [Address(RVA = "0x8653B0", Offset = "0x863DB0", VA = "0x1808653B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B471 token=0x600B471 RVA=0x8653B0");
        }

        [Token(Token = "0x600B472")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B472 token=0x600B472 RVA=0x6C2000");
        }

        [Token(Token = "0x600B473")]
        [Address(RVA = "0x865450", Offset = "0x863E50", VA = "0x180865450")]
        internal void _003CReturnVisualPartsToPool_003Eb__16_0(AmmoPoolObject ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B473 token=0x600B473 RVA=0x865450");
        }
    }

    [Token(Token = "0x400A058")]
    [FieldOffset(Offset = "0x28")]
    private AmmoActivenessData[] _cartridgesTransformsOnRightSide;

    [Token(Token = "0x400A059")]
    [FieldOffset(Offset = "0x30")]
    private AmmoActivenessData[] _emptyBeltCellsOnUsedSide;

    [Token(Token = "0x400A05A")]
    [FieldOffset(Offset = "0x38")]
    private List<AmmoPoolObject> _ammoPoolObjects;

    [Token(Token = "0x400A05B")]
    [FieldOffset(Offset = "0x40")]
    private int _prevSpringAmmoCount;

    [Token(Token = "0x400A05C")]
    [FieldOffset(Offset = "0x44")]
    private int _ammoCountInStart;

    [Token(Token = "0x400A05D")]
    [FieldOffset(Offset = "0x48")]
    private int _prevDiffInAmmoCount;

    [Token(Token = "0x400A05E")]
    [FieldOffset(Offset = "0x4C")]
    private int _maxBeltEmptyCells;

    [Token(Token = "0x400A05F")]
    [FieldOffset(Offset = "0x50")]
    private BeltDetachablePartSpawner _beltDetachablePartSpawner;

    [Token(Token = "0x400A060")]
    [FieldOffset(Offset = "0x58")]
    private bool _beltSpawnerExists;

    [Token(Token = "0x400A061")]
    private const string EMPTY_CELL_IN_USED_SIDE_NAME = "empty_link_";

    [Token(Token = "0x17001AF1")]
    protected virtual int MagazineCount
    {
        [Token(Token = "0x600B461")]
        [Address(RVA = "0x863220", Offset = "0x861C20", VA = "0x180863220", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B461 token=0x600B461 RVA=0x863220"); }
    }

    [Token(Token = "0x600B462")]
    [Address(RVA = "0x863250", Offset = "0x861C50", VA = "0x180863250", Slot = "4")]
    public override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B462 token=0x600B462 RVA=0x863250");
    }

    [Token(Token = "0x600B463")]
    [Address(RVA = "0x863380", Offset = "0x861D80", VA = "0x180863380", Slot = "8")]
    protected override void CacheDataTransforms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B463 token=0x600B463 RVA=0x863380");
    }

    [Token(Token = "0x600B464")]
    [Address(RVA = "0x863B20", Offset = "0x862520", VA = "0x180863B20", Slot = "6")]
    protected override void InitializeVisualOnStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B464 token=0x600B464 RVA=0x863B20");
    }

    [Token(Token = "0x600B465")]
    [Address(RVA = "0x863D20", Offset = "0x862720", VA = "0x180863D20", Slot = "9")]
    protected override void RefreshVisualParts()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B465 token=0x600B465 RVA=0x863D20");
    }

    [Token(Token = "0x600B466")]
    [Address(RVA = "0x863DC0", Offset = "0x8627C0", VA = "0x180863DC0", Slot = "7")]
    protected override void ReturnVisualPartsToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B466 token=0x600B466 RVA=0x863DC0");
    }

    [Token(Token = "0x600B467")]
    [Address(RVA = "0x863F80", Offset = "0x862980", VA = "0x180863F80", Slot = "5")]
    protected override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B467 token=0x600B467 RVA=0x863F80");
    }

    [Token(Token = "0x600B468")]
    [Address(RVA = "0x864050", Offset = "0x862A50", VA = "0x180864050")]
    private void FillAmmoObjectsOnStart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B468 token=0x600B468 RVA=0x864050");
    }

    [Token(Token = "0x600B469")]
    [Address(RVA = "0x863250", Offset = "0x861C50", VA = "0x180863250")]
    private void CheckForDiff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B469 token=0x600B469 RVA=0x863250");
    }

    [Token(Token = "0x600B46A")]
    [Address(RVA = "0x864530", Offset = "0x862F30", VA = "0x180864530")]
    private void UpdateBeltAfterDiff(int updatesCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B46A token=0x600B46A RVA=0x864530");
    }

    [Token(Token = "0x600B46B")]
    [Address(RVA = "0x8645C0", Offset = "0x862FC0", VA = "0x1808645C0")]
    private void CheckUsedPartOfBeltForDetach()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B46B token=0x600B46B RVA=0x8645C0");
    }

    [Token(Token = "0x600B46C")]
    [Address(RVA = "0x864630", Offset = "0x863030", VA = "0x180864630")]
    private void UpdateUsedSideCellOfBelt(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B46C token=0x600B46C RVA=0x864630");
    }

    [Token(Token = "0x600B46D")]
    [Address(RVA = "0x864690", Offset = "0x863090", VA = "0x180864690")]
    private void SpawnUsedPartOfBelt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B46D token=0x600B46D RVA=0x864690");
    }

    [Token(Token = "0x600B46E")]
    [Address(RVA = "0x8646C0", Offset = "0x8630C0", VA = "0x1808646C0")]
    private void MoveAmmoInBeltByOne()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B46E token=0x600B46E RVA=0x8646C0");
    }

    [Token(Token = "0x600B46F")]
    [Address(RVA = "0x865280", Offset = "0x863C80", VA = "0x180865280", Slot = "11")]
    protected virtual int GetBulletPositionForSpawnInBelt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B46F token=0x600B46F RVA=0x865280");
    }

    [Token(Token = "0x600B470")]
    [Address(RVA = "0x8652E0", Offset = "0x863CE0", VA = "0x1808652E0")]
    public BeltMagazineInHandsVisual()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B470 token=0x600B470 RVA=0x8652E0");
    }
}
