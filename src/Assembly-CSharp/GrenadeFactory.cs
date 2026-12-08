// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20008FD")]
public class GrenadeFactory
{
    [Token(Token = "0x60040BF")]
    [Address(RVA = "0x1D40820", Offset = "0x1D3F220", VA = "0x181D40820")]
    public Grenade Create(
        GrenadeSettings grenadeSettings,
        Vector3 position,
        Quaternion rotation,
        Vector3 force,
        ThrowWeap item,
        int playerRaidId,
        float prewarm = 0f,
        bool withBallisticCalculator = true,
        bool isBeingPlanted = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040BF token=0x60040BF RVA=0x1D40820");
    }

    [Token(Token = "0x60040C0")]
    [Address(RVA = "0x1D40C50", Offset = "0x1D3F650", VA = "0x181D40C50", Slot = "4")]
    public virtual SmokeGrenade CreateStillSmokeGrenade(
        string itemId,
        string template,
        Vector3 position,
        Quaternion rotation,
        float time,
        [Optional] MovingPlatform platform
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040C0 token=0x60040C0 RVA=0x1D40C50");
    }

    [Token(Token = "0x60040C1")]
    [Address(RVA = "0x1D41380", Offset = "0x1D3FD80", VA = "0x181D41380", Slot = "5")]
    public virtual VolumetricGrenade CreateStillVolumetricGrenade(
        string itemId,
        string template,
        Vector3 position,
        Quaternion rotation,
        float time,
        [Optional] MovingPlatform platform
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040C1 token=0x60040C1 RVA=0x1D41380");
    }

    [Token(Token = "0x60040C2")]
    [Address(RVA = "0x1D41AB0", Offset = "0x1D404B0", VA = "0x181D41AB0", Slot = "6")]
    public virtual Grenade CreateObservedGrenade(
        string itemId,
        string template,
        Vector3 position,
        Quaternion rotation,
        Vector3 force,
        int playerRaidId,
        float prewarm = 0f,
        bool withBallisticCalculator = true
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040C2 token=0x60040C2 RVA=0x1D41AB0");
    }

    [Token(Token = "0x60040C3")]
    [Address(RVA = "0x1D41D40", Offset = "0x1D40740", VA = "0x181D41D40", Slot = "7")]
    protected virtual SmokeGrenade AddSmokeGrenade(GameObject gameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040C3 token=0x60040C3 RVA=0x1D41D40");
    }

    [Token(Token = "0x60040C4")]
    [Address(RVA = "0x1D41D90", Offset = "0x1D40790", VA = "0x181D41D90", Slot = "8")]
    protected virtual StunGrenade AddStunGrenade(GameObject gameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040C4 token=0x60040C4 RVA=0x1D41D90");
    }

    [Token(Token = "0x60040C5")]
    [Address(RVA = "0x1D41DE0", Offset = "0x1D407E0", VA = "0x181D41DE0", Slot = "9")]
    protected virtual VolumetricGrenade AddVolumetricGrenade(GameObject gameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040C5 token=0x60040C5 RVA=0x1D41DE0");
    }

    [Token(Token = "0x60040C6")]
    [Address(RVA = "0x1D41E30", Offset = "0x1D40830", VA = "0x181D41E30", Slot = "10")]
    protected virtual Grenade AddGrenade(GameObject gameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040C6 token=0x60040C6 RVA=0x1D41E30");
    }

    [Token(Token = "0x60040C7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GrenadeFactory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060040C7 token=0x60040C7 RVA=0x6C2000");
    }
}
