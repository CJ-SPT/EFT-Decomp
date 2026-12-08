// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.ArtilleryShelling.Client;

[Token(Token = "0x200162B")]
public class ArtilleryClientProjectilesPool
{
    [Token(Token = "0x4008518")]
    private const string PROJECTILE_PREFAB_PATH = "weapon_mine_om_82mm_template";

    [Token(Token = "0x4008519")]
    [FieldOffset(Offset = "0x10")]
    private ObjectPool<ArtilleryProjectileClient> _artilleryProjectilePool;

    [Token(Token = "0x400851A")]
    [FieldOffset(Offset = "0x18")]
    private UnityEngine.Object _artilleryProjectileObject;

    [Token(Token = "0x400851B")]
    [FieldOffset(Offset = "0x20")]
    private ArtilleryShellingGlobalSettings _artilleryShellingSettings;

    [Token(Token = "0x6008E73")]
    [Address(RVA = "0x2481C10", Offset = "0x2480610", VA = "0x182481C10")]
    public void InitPool(int capacity, ArtilleryShellingGlobalSettings artilleryShellingSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E73 token=0x6008E73 RVA=0x2481C10");
    }

    [Token(Token = "0x6008E74")]
    [Address(RVA = "0x2481E20", Offset = "0x2480820", VA = "0x182481E20")]
    public ArtilleryProjectileClient GetProjectile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E74 token=0x6008E74 RVA=0x2481E20");
    }

    [Token(Token = "0x6008E75")]
    [Address(RVA = "0x2481ED0", Offset = "0x24808D0", VA = "0x182481ED0")]
    public void ReturnProjectile(ArtilleryProjectileClient projectile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E75 token=0x6008E75 RVA=0x2481ED0");
    }

    [Token(Token = "0x6008E76")]
    [Address(RVA = "0x2481F50", Offset = "0x2480950", VA = "0x182481F50")]
    private ArtilleryProjectileClient CreateNewPoolElement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E76 token=0x6008E76 RVA=0x2481F50");
    }

    [Token(Token = "0x6008E77")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ArtilleryClientProjectilesPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E77 token=0x6008E77 RVA=0x6C2000");
    }
}
