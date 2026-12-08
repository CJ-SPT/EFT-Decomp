// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

namespace CommonAssets.Scripts.ArtilleryShelling.Client;

[Token(Token = "0x200162C")]
public class ArtilleryProjectileClient : MonoBehaviour
{
    [Token(Token = "0x400851C")]
    [FieldOffset(Offset = "0x20")]
    public int id;

    [Token(Token = "0x400851D")]
    [FieldOffset(Offset = "0x28")]
    public Action<ArtilleryProjectileClient> ExplosionEvent;

    [Token(Token = "0x400851E")]
    [FieldOffset(Offset = "0x30")]
    private Vector3 _targetPosition;

    [Token(Token = "0x400851F")]
    [FieldOffset(Offset = "0x3C")]
    private bool _flyOn;

    [Token(Token = "0x4008520")]
    private const float FLY_LERP_VALUE = 0.3f;

    [Token(Token = "0x4008521")]
    private const string MORTAR_EFFECT_NAME = "Artillery_mine";

    [Token(Token = "0x4008522")]
    [FieldOffset(Offset = "0x40")]
    private ArtilleryProjectileExplosiveItem _explosiveItem;

    [Token(Token = "0x4008523")]
    [FieldOffset(Offset = "0x48")]
    private bool _hasAuthority;

    [Token(Token = "0x170014C8")]
    private static IBallisticsCalculator Calculator
    {
        [Token(Token = "0x6008E78")]
        [Address(RVA = "0x2482090", Offset = "0x2480A90", VA = "0x182482090")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E78 token=0x6008E78 RVA=0x2482090"); }
    }

    [Token(Token = "0x6008E79")]
    [Address(RVA = "0x2482120", Offset = "0x2480B20", VA = "0x182482120")]
    public ArtilleryProjectileClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E79 token=0x6008E79 RVA=0x2482120");
    }

    [Token(Token = "0x6008E7A")]
    [Address(RVA = "0x2482260", Offset = "0x2480C60", VA = "0x182482260")]
    public void Init(int projectileId, bool hasAuthority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E7A token=0x6008E7A RVA=0x2482260");
    }

    [Token(Token = "0x6008E7B")]
    [Address(RVA = "0x24822A0", Offset = "0x2480CA0", VA = "0x1824822A0")]
    public void Deinit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E7B token=0x6008E7B RVA=0x24822A0");
    }

    [Token(Token = "0x6008E7C")]
    [Address(RVA = "0x2482320", Offset = "0x2480D20", VA = "0x182482320")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E7C token=0x6008E7C RVA=0x2482320");
    }

    [Token(Token = "0x6008E7D")]
    [Address(RVA = "0x2482330", Offset = "0x2480D30", VA = "0x182482330")]
    public void SyncProjectileState(ref ArtilleryProjectileSyncPacket packet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E7D token=0x6008E7D RVA=0x2482330");
    }

    [Token(Token = "0x6008E7E")]
    [Address(RVA = "0x2482350", Offset = "0x2480D50", VA = "0x182482350")]
    private void FlyProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E7E token=0x6008E7E RVA=0x2482350");
    }

    [Token(Token = "0x6008E7F")]
    [Address(RVA = "0x2482580", Offset = "0x2480F80", VA = "0x182482580")]
    private void OnExplosion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E7F token=0x6008E7F RVA=0x2482580");
    }

    [Token(Token = "0x6008E80")]
    [Address(RVA = "0x2482A70", Offset = "0x2481470", VA = "0x182482A70")]
    private void Explosion(ArtilleryProjectileExplosiveItem mineData, Vector3 explosionPosition, IBallisticsCalculator ballisticsCalculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E80 token=0x6008E80 RVA=0x2482A70");
    }

    [Token(Token = "0x6008E81")]
    [Address(RVA = "0x2482C40", Offset = "0x2481640", VA = "0x182482C40")]
    public void SetExplosiveItemParams(ArtilleryProjectileExplosionParams explosiveParams)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E81 token=0x6008E81 RVA=0x2482C40");
    }

    [Token(Token = "0x6008E82")]
    [Address(RVA = "0x2482C60", Offset = "0x2481660", VA = "0x182482C60")]
    private DamageInfo GetDamageInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008E82 token=0x6008E82 RVA=0x2482C60");
    }
}
