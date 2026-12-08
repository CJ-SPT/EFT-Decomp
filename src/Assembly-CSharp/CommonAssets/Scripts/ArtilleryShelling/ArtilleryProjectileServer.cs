// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.ArtilleryShelling;

[Token(Token = "0x2001626")]
public class ArtilleryProjectileServer
{
    [Token(Token = "0x40084F0")]
    [FieldOffset(Offset = "0x10")]
    public int id;

    [Token(Token = "0x40084F1")]
    [FieldOffset(Offset = "0x14")]
    public Vector3 finalPosition;

    [Token(Token = "0x40084F2")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 startPosition;

    [Token(Token = "0x40084F3")]
    [FieldOffset(Offset = "0x2C")]
    public Vector3 currentPosition;

    [Token(Token = "0x40084F4")]
    [FieldOffset(Offset = "0x38")]
    public bool explosion;

    [Token(Token = "0x40084F5")]
    [FieldOffset(Offset = "0x39")]
    public bool firstInShellingForZone;

    [Token(Token = "0x40084F6")]
    [FieldOffset(Offset = "0x3A")]
    public bool lastInShellingForZone;

    [Token(Token = "0x40084F7")]
    [FieldOffset(Offset = "0x3B")]
    public bool firstInRoundForZone;

    [Token(Token = "0x40084F8")]
    [FieldOffset(Offset = "0x3C")]
    public bool lastInRoundForZone;

    [Token(Token = "0x40084F9")]
    [FieldOffset(Offset = "0x40")]
    public float speed;

    [Token(Token = "0x40084FA")]
    [FieldOffset(Offset = "0x44")]
    public float arcHeight;

    [Token(Token = "0x40084FB")]
    [FieldOffset(Offset = "0x48")]
    public Vector2 explosionDistnaceRange;

    [Token(Token = "0x40084FC")]
    [FieldOffset(Offset = "0x50")]
    public string zoneID;

    [Token(Token = "0x40084FD")]
    [FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private Action<ArtilleryProjectileServer> m_ExplosionEvent;

    [Token(Token = "0x40084FE")]
    [FieldOffset(Offset = "0x60")]
    private bool _flyOn;

    [Token(Token = "0x40084FF")]
    [FieldOffset(Offset = "0x64")]
    private Vector3 _forward;

    [Token(Token = "0x4008500")]
    [FieldOffset(Offset = "0x70")]
    private ArtilleryProjectileExplosiveItem _explosiveItem;

    [Token(Token = "0x170014C7")]
    private static IBallisticsCalculator Calculator
    {
        [Token(Token = "0x6008E4E")]
        [Address(RVA = "0x247E700", Offset = "0x247D100", VA = "0x18247E700")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E4E token=0x6008E4E RVA=0x247E700"); }
    }

    [Token(Token = "0x14000169")]
    public event Action<ArtilleryProjectileServer> ExplosionEvent
    {
        [Token(Token = "0x6008E4C")]
        [Address(RVA = "0x247E4E0", Offset = "0x247CEE0", VA = "0x18247E4E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E4C token=0x6008E4C RVA=0x247E4E0"); }
        [Token(Token = "0x6008E4D")]
        [Address(RVA = "0x247E5F0", Offset = "0x247CFF0", VA = "0x18247E5F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E4D token=0x6008E4D RVA=0x247E5F0"); }
    }

    [Token(Token = "0x6008E4F")]
    [Address(RVA = "0x247E790", Offset = "0x247D190", VA = "0x18247E790")]
    public ArtilleryProjectileServer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E4F token=0x6008E4F RVA=0x247E790");
    }

    [Token(Token = "0x6008E50")]
    [Address(RVA = "0x247EA30", Offset = "0x247D430", VA = "0x18247EA30")]
    public void OnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E50 token=0x6008E50 RVA=0x247EA30");
    }

    [Token(Token = "0x6008E51")]
    [Address(RVA = "0x247EA40", Offset = "0x247D440", VA = "0x18247EA40")]
    public void SetExplosiveItemParams(ArtilleryProjectileExplosionParams explosiveParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E51 token=0x6008E51 RVA=0x247EA40");
    }

    [Token(Token = "0x6008E52")]
    [Address(RVA = "0x247EA60", Offset = "0x247D460", VA = "0x18247EA60")]
    public void InitFly(
        Vector3 startPos,
        Vector3 finalPos,
        Vector2 ExplosionDistnace,
        string idZone,
        bool firstInShellingZone,
        bool lastInShellingZone,
        bool firstInRound,
        bool lastInRound
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E52 token=0x6008E52 RVA=0x247EA60");
    }

    [Token(Token = "0x6008E53")]
    [Address(RVA = "0x247EBC0", Offset = "0x247D5C0", VA = "0x18247EBC0")]
    public void Deactivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E53 token=0x6008E53 RVA=0x247EBC0");
    }

    [Token(Token = "0x6008E54")]
    [Address(RVA = "0x247EC60", Offset = "0x247D660", VA = "0x18247EC60")]
    public ArtilleryProjectileSyncPacket GetNetPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E54 token=0x6008E54 RVA=0x247EC60");
    }

    [Token(Token = "0x6008E55")]
    [Address(RVA = "0x247EC80", Offset = "0x247D680", VA = "0x18247EC80")]
    private void FlyProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E55 token=0x6008E55 RVA=0x247EC80");
    }

    [Token(Token = "0x6008E56")]
    [Address(RVA = "0x247EFB0", Offset = "0x247D9B0", VA = "0x18247EFB0")]
    private void Explosion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E56 token=0x6008E56 RVA=0x247EFB0");
    }

    [Token(Token = "0x6008E57")]
    [Address(RVA = "0x247F270", Offset = "0x247DC70", VA = "0x18247F270")]
    private void Explosion(ArtilleryProjectileExplosiveItem mineData, Vector3 explosionPosition, IBallisticsCalculator ballisticsCalculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E57 token=0x6008E57 RVA=0x247F270");
    }

    [Token(Token = "0x6008E58")]
    [Address(RVA = "0x247F410", Offset = "0x247DE10", VA = "0x18247F410")]
    private DamageInfo GetDamageInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E58 token=0x6008E58 RVA=0x247F410");
    }
}
