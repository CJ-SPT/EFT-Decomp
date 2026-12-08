// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000910")]
[DisallowMultipleComponent]
public class MagVisualController : WeaponModPoolObject
{
    [Serializable]
    [Token(Token = "0x2000911")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40034FD")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40034FE")]
        [FieldOffset(Offset = "0x8")]
        public static Action<AmmoPoolObject> _003C_003E9__10_0;

        [Token(Token = "0x600413B")]
        [Address(RVA = "0x1D4D210", Offset = "0x1D4BC10", VA = "0x181D4D210")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600413B token=0x600413B RVA=0x1D4D210");
        }

        [Token(Token = "0x600413C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600413C token=0x600413C RVA=0x6C2000");
        }

        [Token(Token = "0x600413D")]
        [Address(RVA = "0x1D4D2B0", Offset = "0x1D4BCB0", VA = "0x181D4D2B0")]
        internal void _003CReturnAmmo_003Eb__10_0(AmmoPoolObject ammo)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600413D token=0x600413D RVA=0x1D4D2B0");
        }
    }

    [Token(Token = "0x40034F6")]
    private const string PATRON_TRANSFORM_NAME = "patron_";

    [Token(Token = "0x40034F7")]
    [FieldOffset(Offset = "0x98")]
    private AmmoActivenessData[] _cartridgesTransforms;

    [Token(Token = "0x40034F8")]
    [FieldOffset(Offset = "0xA0")]
    private Magazine _mag;

    [Token(Token = "0x40034F9")]
    [FieldOffset(Offset = "0xA8")]
    private List<AmmoPoolObject> _ammoPoolObjects;

    [Token(Token = "0x40034FA")]
    [FieldOffset(Offset = "0xB0")]
    private Animation _springAnimation;

    [Token(Token = "0x40034FB")]
    [FieldOffset(Offset = "0xB8")]
    private int _prevSpringAmmoCount;

    [Token(Token = "0x40034FC")]
    [FieldOffset(Offset = "0xBC")]
    private bool _isAnimated;

    [Token(Token = "0x6004131")]
    [Address(RVA = "0x1D4B350", Offset = "0x1D49D50", VA = "0x181D4B350")]
    private void CacheData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004131 token=0x6004131 RVA=0x1D4B350");
    }

    [Token(Token = "0x6004132")]
    public override void OnCreatePoolObject<TAssetPoolObject>([CanBeNull] AbstractAssetsPool<TAssetPoolObject> assetsPoolParent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004132 token=0x6004132 RVA=unavailable");
    }

    [Token(Token = "0x6004133")]
    [Address(RVA = "0x1D4B7C0", Offset = "0x1D4A1C0", VA = "0x181D4B7C0", Slot = "5")]
    protected override void ReturnToPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004133 token=0x6004133 RVA=0x1D4B7C0");
    }

    [Token(Token = "0x6004134")]
    [Address(RVA = "0x1D4B840", Offset = "0x1D4A240", VA = "0x181D4B840")]
    public void ReturnAmmo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004134 token=0x6004134 RVA=0x1D4B840");
    }

    [Token(Token = "0x6004135")]
    [Address(RVA = "0x1D4BA00", Offset = "0x1D4A400", VA = "0x181D4BA00")]
    public void InitMagazine(Magazine mag, IPlayer player, bool isAnimated = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004135 token=0x6004135 RVA=0x1D4BA00");
    }

    [Token(Token = "0x6004136")]
    [Address(RVA = "0x1D4BFE0", Offset = "0x1D4A9E0", VA = "0x181D4BFE0")]
    public void ObservedUpdate(int magCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004136 token=0x6004136 RVA=0x1D4BFE0");
    }

    [Token(Token = "0x6004137")]
    [Address(RVA = "0x1D4C350", Offset = "0x1D4AD50", VA = "0x181D4C350", Slot = "11")]
    public virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004137 token=0x6004137 RVA=0x1D4C350");
    }

    [Token(Token = "0x6004138")]
    [Address(RVA = "0x1D4C6E0", Offset = "0x1D4B0E0", VA = "0x181D4C6E0")]
    private void ObservedRefreshSpring(int magCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004138 token=0x6004138 RVA=0x1D4C6E0");
    }

    [Token(Token = "0x6004139")]
    [Address(RVA = "0x1D4CBC0", Offset = "0x1D4B5C0", VA = "0x181D4CBC0")]
    private void RefreshSpring()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004139 token=0x6004139 RVA=0x1D4CBC0");
    }

    [Token(Token = "0x600413A")]
    [Address(RVA = "0x1D4D100", Offset = "0x1D4BB00", VA = "0x181D4D100")]
    public MagVisualController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600413A token=0x600413A RVA=0x1D4D100");
    }
}
