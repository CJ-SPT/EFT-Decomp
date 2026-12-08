// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B64")]
public class KnifeCollider : MonoBehaviour
{
    [Token(Token = "0x4009F73")]
    [FieldOffset(Offset = "0x20")]
    public BoxCollider Collider;

    [Token(Token = "0x4009F74")]
    [FieldOffset(Offset = "0x28")]
    public Vector3 CastDirection;

    [Token(Token = "0x4009F75")]
    [FieldOffset(Offset = "0x38")]
    public RaycastHit[] hits;

    [Token(Token = "0x4009F76")]
    [FieldOffset(Offset = "0x40")]
    public Action<Player.KnifeRaycastHit> OnHit;

    [Token(Token = "0x4009F77")]
    [FieldOffset(Offset = "0x48")]
    public float MaxDistance;

    [Token(Token = "0x4009F78")]
    [FieldOffset(Offset = "0x50")]
    internal Player.BaseKnifeController Knife;

    [Token(Token = "0x4009F79")]
    [FieldOffset(Offset = "0x58")]
    internal Player Owner;

    [Token(Token = "0x4009F7A")]
    [FieldOffset(Offset = "0x60")]
    public int _hitMask;

    [Token(Token = "0x4009F7B")]
    [FieldOffset(Offset = "0x64")]
    public int _spiritMask;

    [Token(Token = "0x4009F7C")]
    [FieldOffset(Offset = "0x68")]
    private Collider[] _hitColliders;

    [Token(Token = "0x4009F7D")]
    [FieldOffset(Offset = "0x70")]
    private bool _drawDebug;

    [Token(Token = "0x4009F7E")]
    [FieldOffset(Offset = "0x74")]
    private Vector3 _drawDebugCenter;

    [Token(Token = "0x4009F7F")]
    [FieldOffset(Offset = "0x80")]
    private Vector3 _drawDebugSize;

    [Token(Token = "0x4009F80")]
    [FieldOffset(Offset = "0x8C")]
    private Quaternion _drawDebugRotation;

    [Token(Token = "0x4009F81")]
    [FieldOffset(Offset = "0xA0")]
    private HashSet<Player> _affectedPlayers;

    [Token(Token = "0x4009F82")]
    [FieldOffset(Offset = "0xA8")]
    private Vector3 _colliderScaleMultiplier;

    [Token(Token = "0x4009F83")]
    [FieldOffset(Offset = "0xB8")]
    public Func<Vector3> GetPlayerOrientation;

    [Token(Token = "0x4009F84")]
    [FieldOffset(Offset = "0xC0")]
    public Func<PlayerBones> GetPlayerBones;

    [Token(Token = "0x4009F85")]
    [FieldOffset(Offset = "0xC8")]
    public bool isInfectedPlayer;

    [Token(Token = "0x4009F86")]
    [FieldOffset(Offset = "0xD0")]
    private HashSet<IPlayer> _hittedColliders;

    [Token(Token = "0x4009F87")]
    [FieldOffset(Offset = "0xD8")]
    [Header("Server setting")]
    [SerializeField]
    private float _weaponRootExtension;

    [Token(Token = "0x600B32B")]
    [Address(RVA = "0x8444A0", Offset = "0x842EA0", VA = "0x1808444A0")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B32B token=0x600B32B RVA=0x8444A0");
    }

    [Token(Token = "0x600B32C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void OnFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B32C token=0x600B32C RVA=0x6C2000");
    }

    [Token(Token = "0x600B32D")]
    [Address(RVA = "0x8444D0", Offset = "0x842ED0", VA = "0x1808444D0")]
    public void OnFireEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B32D token=0x600B32D RVA=0x8444D0");
    }

    [Token(Token = "0x600B32E")]
    [Address(RVA = "0x844580", Offset = "0x842F80", VA = "0x180844580")]
    public void SetBotParameters(Vector3 colliderScaleMultiplier)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B32E token=0x600B32E RVA=0x844580");
    }

    [Token(Token = "0x600B32F")]
    [Address(RVA = "0x8445A0", Offset = "0x842FA0", VA = "0x1808445A0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B32F token=0x600B32F RVA=0x8445A0");
    }

    [Token(Token = "0x600B330")]
    [Address(RVA = "0x844890", Offset = "0x843290", VA = "0x180844890")]
    private void ManualUpdateClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B330 token=0x600B330 RVA=0x844890");
    }

    [Token(Token = "0x600B331")]
    [Address(RVA = "0x8459E0", Offset = "0x8443E0", VA = "0x1808459E0")]
    private bool AllCollidersNotYours(Collider hitCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B331 token=0x600B331 RVA=0x8459E0");
    }

    [Token(Token = "0x600B332")]
    [Address(RVA = "0x845D30", Offset = "0x844730", VA = "0x180845D30")]
    private void ManualUpdateServerAI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B332 token=0x600B332 RVA=0x845D30");
    }

    [Token(Token = "0x600B333")]
    [Address(RVA = "0x845F30", Offset = "0x844930", VA = "0x180845F30")]
    private void DoSlice(Vector3 startPoint, Vector3 direction, Vector3 castSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B333 token=0x600B333 RVA=0x845F30");
    }

    [Token(Token = "0x600B334")]
    [Address(RVA = "0x846AD0", Offset = "0x8454D0", VA = "0x180846AD0")]
    private void SyncVictimBodyParts(PlayerSpirit victimSpirit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B334 token=0x600B334 RVA=0x846AD0");
    }

    [Token(Token = "0x600B335")]
    [Address(RVA = "0x846B80", Offset = "0x845580", VA = "0x180846B80")]
    private void HitPlayerBodyParts(Vector3 startPoint, Vector3 direction, Player victimPlayer, Vector3 castSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B335 token=0x600B335 RVA=0x846B80");
    }

    [Token(Token = "0x600B336")]
    [Address(RVA = "0x847010", Offset = "0x845A10", VA = "0x180847010")]
    private PlayerSpirit FindVictimSpirit(Vector3 startPoint, Vector3 direction, Vector3 castSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B336 token=0x600B336 RVA=0x847010");
    }

    [Token(Token = "0x600B337")]
    [Address(RVA = "0x847550", Offset = "0x845F50", VA = "0x180847550")]
    private float GetMaxAvailableDistance(Vector3 startPoint, Vector3 direction, float maxDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B337 token=0x600B337 RVA=0x847550");
    }

    [Token(Token = "0x600B338")]
    [Address(RVA = "0x847750", Offset = "0x846150", VA = "0x180847750")]
    private int Overlap(Vector3 startPoint, Vector3 direction, int mask, Collider[] colliders, Vector3 castSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B338 token=0x600B338 RVA=0x847750");
    }

    [Token(Token = "0x600B339")]
    [Address(RVA = "0x847CC0", Offset = "0x8466C0", VA = "0x180847CC0")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B339 token=0x600B339 RVA=0x847CC0");
    }

    [Token(Token = "0x600B33A")]
    [Address(RVA = "0x847F30", Offset = "0x846930", VA = "0x180847F30")]
    public KnifeCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B33A token=0x600B33A RVA=0x847F30");
    }
}
