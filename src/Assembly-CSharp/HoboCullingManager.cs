// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.GlobalEvents;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EDA")]
public class HoboCullingManager : ComponentSystem<DisablerCullingObjectBase, HoboCullingManager>
{
    [Token(Token = "0x4005C40")]
    [FieldOffset(Offset = "0x30")]
    private Action _unsubscribe;

    [Token(Token = "0x4005C41")]
    [FieldOffset(Offset = "0x38")]
    private Collider[] _triggerHits;

    [Token(Token = "0x4005C42")]
    [FieldOffset(Offset = "0x40")]
    private Collider[] _triggerHitsBuffer;

    [Token(Token = "0x4005C43")]
    [FieldOffset(Offset = "0x48")]
    private int _cullingTriggerLayerRaidId;

    [Token(Token = "0x17000F94")]
    protected override bool HasUpdate
    {
        [Token(Token = "0x60064FF")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x060064FF nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17000F95")]
    protected override bool HasLateUpdate
    {
        [Token(Token = "0x6006500")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "7")]
        get
        {
            // Reimplemented token=0x06006500 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6006501")]
    [Address(RVA = "0x2089BA0", Offset = "0x20885A0", VA = "0x182089BA0", Slot = "8")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006501 token=0x6006501 RVA=0x2089BA0");
    }

    [Token(Token = "0x6006502")]
    [Address(RVA = "0x2089CC0", Offset = "0x20886C0", VA = "0x182089CC0", Slot = "9")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006502 token=0x6006502 RVA=0x2089CC0");
    }

    [Token(Token = "0x6006503")]
    [Address(RVA = "0x2089D10", Offset = "0x2088710", VA = "0x182089D10")]
    private void OnSpectatorTargetChanged(LocalSpectatorTargetChangedEvent targetEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006503 token=0x6006503 RVA=0x2089D10");
    }

    [Token(Token = "0x6006504")]
    [Address(RVA = "0x2089D70", Offset = "0x2088770", VA = "0x182089D70")]
    private static void SetObservedPlayerCullingTriggerLayerEnabled(int raidId, bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006504 token=0x6006504 RVA=0x2089D70");
    }

    [Token(Token = "0x6006505")]
    [Address(RVA = "0x2089E20", Offset = "0x2088820", VA = "0x182089E20")]
    private void RefreshSpectatorTarget(int newTargetRaidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006505 token=0x6006505 RVA=0x2089E20");
    }

    [Token(Token = "0x6006506")]
    [Address(RVA = "0x208A020", Offset = "0x2088A20", VA = "0x18208A020")]
    private void SimulateTriggersEnterForTarget(ICharacterController characterController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006506 token=0x6006506 RVA=0x208A020");
    }

    [Token(Token = "0x6006507")]
    [Address(RVA = "0x1C02710", Offset = "0x1C01110", VA = "0x181C02710", Slot = "12")]
    protected override void UpdateComponent(DisablerCullingObjectBase component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006507 token=0x6006507 RVA=0x1C02710");
    }

    [Token(Token = "0x6006508")]
    [Address(RVA = "0x208A4B0", Offset = "0x2088EB0", VA = "0x18208A4B0", Slot = "13")]
    protected override void LateUpdateComponent(DisablerCullingObjectBase component)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006508 token=0x6006508 RVA=0x208A4B0");
    }

    [Token(Token = "0x6006509")]
    [Address(RVA = "0x208A4F0", Offset = "0x2088EF0", VA = "0x18208A4F0")]
    public HoboCullingManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006509 token=0x6006509 RVA=0x208A4F0");
    }
}
