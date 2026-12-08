// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003600")]
public sealed class MinefieldView : MonoBehaviour
{
    [Token(Token = "0x401149B")]
    private const float RAYCAST_LENGTH = 3f;

    [Token(Token = "0x401149C")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Minefield _minefield;

    [Token(Token = "0x401149D")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private string _effectName;

    [Token(Token = "0x401149E")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _cameraShakeRange;

    [Token(Token = "0x401149F")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private Vector3 _explosionLocalPosition;

    [Token(Token = "0x40114A0")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private bool _raycastToTheGround;

    [Token(Token = "0x40114A1")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private LayerMask _raycastMask;

    [Token(Token = "0x6014B7B")]
    [Address(RVA = "0x13D1E40", Offset = "0x13D0840", VA = "0x1813D1E40")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B7B token=0x6014B7B RVA=0x13D1E40");
    }

    [Token(Token = "0x6014B7C")]
    [Address(RVA = "0x13D1EE0", Offset = "0x13D08E0", VA = "0x1813D1EE0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B7C token=0x6014B7C RVA=0x13D1EE0");
    }

    [Token(Token = "0x6014B7D")]
    [Address(RVA = "0x13D1F80", Offset = "0x13D0980", VA = "0x1813D1F80")]
    private void MinefieldOnPlayerShotEvent(IObserverToPlayerBridge player, BorderZone zone, float arg3, bool willHit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B7D token=0x6014B7D RVA=0x13D1F80");
    }

    [Token(Token = "0x6014B7E")]
    [Address(RVA = "0x13D2600", Offset = "0x13D1000", VA = "0x1813D2600")]
    private static void ApplyMinefieldHitReaction(IPlayer zonePlayer, Vector3 explosionPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B7E token=0x6014B7E RVA=0x13D2600");
    }

    [Token(Token = "0x6014B7F")]
    [Address(RVA = "0x13D2DA0", Offset = "0x13D17A0", VA = "0x1813D2DA0")]
    public MinefieldView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B7F token=0x6014B7F RVA=0x13D2DA0");
    }
}
