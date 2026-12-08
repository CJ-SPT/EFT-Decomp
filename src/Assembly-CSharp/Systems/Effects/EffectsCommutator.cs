// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace Systems.Effects;

[Token(Token = "0x2000F89")]
public class EffectsCommutator : MonoBehaviour
{
    [Token(Token = "0x40060FE")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Vector2 _minMaxBleedingSpawnDelta;

    [Token(Token = "0x40060FF")]
    [FieldOffset(Offset = "0x28")]
    private Effects.Effect[] _effects;

    [Token(Token = "0x4006100")]
    [FieldOffset(Offset = "0x30")]
    private List<Vector3> _hitPointsOfFrame;

    [Token(Token = "0x4006101")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<KeyValuePair<IPlayer, float>> _playerBleedingDecalTimes;

    [Token(Token = "0x4006102")]
    private const int HAMMER_HIT_BODY = 3;

    [Token(Token = "0x4006103")]
    private const int HAMMER_HIT = 4;

    [Token(Token = "0x600693D")]
    [Address(RVA = "0x211A630", Offset = "0x2119030", VA = "0x18211A630")]
    public void PlayerMeshesHit(List<BodyRenderer> renderers, Vector3 point, Vector3 direction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600693D token=0x600693D RVA=0x211A630");
    }

    [Token(Token = "0x600693E")]
    [Address(RVA = "0x211A7E0", Offset = "0x21191E0", VA = "0x18211A7E0")]
    public void PlayHitEffect(Shot info, PlayerHitInfo playerHitInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600693E token=0x600693E RVA=0x211A7E0");
    }

    [Token(Token = "0x600693F")]
    [Address(RVA = "0x211B080", Offset = "0x2119A80", VA = "0x18211B080")]
    private bool IsHitPointAlreadyProcessed(Vector3 hitPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600693F token=0x600693F RVA=0x211B080");
    }

    [Token(Token = "0x6006940")]
    [Address(RVA = "0x211B190", Offset = "0x2119B90", VA = "0x18211B190")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006940 token=0x6006940 RVA=0x211B190");
    }

    [Token(Token = "0x6006941")]
    [Address(RVA = "0x211B1A0", Offset = "0x2119BA0", VA = "0x18211B1A0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006941 token=0x6006941 RVA=0x211B1A0");
    }

    [Token(Token = "0x6006942")]
    [Address(RVA = "0x211B1F0", Offset = "0x2119BF0", VA = "0x18211B1F0")]
    private static void CheckEnvironmentHitAfterBodyHit(Shot fragment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006942 token=0x6006942 RVA=0x211B1F0");
    }

    [Token(Token = "0x6006943")]
    [Address(RVA = "0x211B600", Offset = "0x211A000", VA = "0x18211B600")]
    public void PlayKnifeHitEffect(DamageInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006943 token=0x6006943 RVA=0x211B600");
    }

    [Token(Token = "0x6006944")]
    [Address(RVA = "0x211C000", Offset = "0x211AA00", VA = "0x18211C000")]
    public void PlayKnifeHitEffect(BallisticCollider collider, Vector3 hitPoint, Vector3 hitNormal, Knife knife)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006944 token=0x6006944 RVA=0x211C000");
    }

    [Token(Token = "0x6006945")]
    [Address(RVA = "0x211C4E0", Offset = "0x211AEE0", VA = "0x18211C4E0")]
    public void StartBleedingForPlayer(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006945 token=0x6006945 RVA=0x211C4E0");
    }

    [Token(Token = "0x6006946")]
    [Address(RVA = "0x211C7A0", Offset = "0x211B1A0", VA = "0x18211C7A0")]
    public void StopBleedingForPlayer(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006946 token=0x6006946 RVA=0x211C7A0");
    }

    [Token(Token = "0x6006947")]
    [Address(RVA = "0x211C880", Offset = "0x211B280", VA = "0x18211C880")]
    public void UpdatePlayersBleedings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006947 token=0x6006947 RVA=0x211C880");
    }

    [Token(Token = "0x6006948")]
    [Address(RVA = "0x211CCE0", Offset = "0x211B6E0", VA = "0x18211CCE0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006948 token=0x6006948 RVA=0x211CCE0");
    }

    [Token(Token = "0x6006949")]
    [Address(RVA = "0x211CD50", Offset = "0x211B750", VA = "0x18211CD50")]
    public EffectsCommutator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006949 token=0x6006949 RVA=0x211CD50");
    }
}
