// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000ED8")]
[ScriptOrder(21000)]
public abstract class DisablerCullingObjectBase : UpdateInEditorSystemComponent<DisablerCullingObjectBase>, IPreProcessHandler
{
    [Token(Token = "0x4005C34")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    protected List<Collider> _colliders;

    [Token(Token = "0x4005C35")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    protected List<Collider> _inverseColliders;

    [Token(Token = "0x4005C36")]
    [FieldOffset(Offset = "0x30")]
    protected List<ColliderReporter> _enteredColliders;

    [Token(Token = "0x4005C37")]
    [FieldOffset(Offset = "0x38")]
    protected List<ColliderReporter> _enteredInverseColliders;

    [Token(Token = "0x4005C38")]
    [FieldOffset(Offset = "0x40")]
    protected List<ColliderReporter> _colliderReporters;

    [Token(Token = "0x4005C39")]
    [FieldOffset(Offset = "0x48")]
    protected List<ColliderReporter> _inverseColliderReporters;

    [Token(Token = "0x4005C3A")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static int SpectatingTargetRaidId__BackingField;

    [Token(Token = "0x4005C3B")]
    [FieldOffset(Offset = "0x50")]
    protected bool _updateComponentsStatus;

    [Token(Token = "0x17000F92")]
    public virtual bool HasEntered
    {
        [Token(Token = "0x60064E2")]
        [Address(RVA = "0x2087E50", Offset = "0x2086850", VA = "0x182087E50", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064E2 token=0x60064E2 RVA=0x2087E50"); }
    }

    [Token(Token = "0x17000F93")]
    internal static int SpectatingTargetRaidId
    {
        [Token(Token = "0x60064EF")]
        [Address(RVA = "0x20889F0", Offset = "0x20873F0", VA = "0x1820889F0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064EF token=0x60064EF RVA=0x20889F0"); }
        [Token(Token = "0x60064F0")]
        [Address(RVA = "0x2088A30", Offset = "0x2087430", VA = "0x182088A30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064F0 token=0x60064F0 RVA=0x2088A30"); }
    }

    [Token(Token = "0x60064E3")]
    [Address(RVA = "0x2087EB0", Offset = "0x20868B0", VA = "0x182087EB0", Slot = "10")]
    public virtual void OnPreProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064E3 token=0x60064E3 RVA=0x2087EB0");
    }

    [Token(Token = "0x60064E4")]
    [Address(RVA = "0x2087ED0", Offset = "0x20868D0", VA = "0x182087ED0")]
    protected void CollidersNullCheck()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064E4 token=0x60064E4 RVA=0x2087ED0");
    }

    [Token(Token = "0x60064E5")]
    [Address(RVA = "0x2087F00", Offset = "0x2086900", VA = "0x182087F00")]
    protected void CollidersNullCheck(ref List<Collider> colliders)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064E5 token=0x60064E5 RVA=0x2087F00");
    }

    [Token(Token = "0x60064E6")]
    [Address(RVA = "0x2088140", Offset = "0x2086B40", VA = "0x182088140", Slot = "4")]
    protected override void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064E6 token=0x60064E6 RVA=0x2088140");
    }

    [Token(Token = "0x60064E7")]
    [Address(RVA = "0x2088220", Offset = "0x2086C20", VA = "0x182088220", Slot = "11")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064E7 token=0x60064E7 RVA=0x2088220");
    }

    [Token(Token = "0x60064E8")]
    [Address(RVA = "0x2087ED0", Offset = "0x20868D0", VA = "0x182087ED0", Slot = "12")]
    public virtual void PrepareCullingObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064E8 token=0x60064E8 RVA=0x2087ED0");
    }

    [Token(Token = "0x60064E9")]
    [Address(RVA = "0x2088280", Offset = "0x2086C80", VA = "0x182088280", Slot = "6")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064E9 token=0x60064E9 RVA=0x2088280");
    }

    [Token(Token = "0x60064EA")]
    [Address(RVA = "0x2088520", Offset = "0x2086F20", VA = "0x182088520", Slot = "7")]
    public override void ManualUpdate(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064EA token=0x60064EA RVA=0x2088520");
    }

    [Token(Token = "0x60064EB")]
    protected abstract void SetComponentsEnabled(bool hasEntered);

    [Token(Token = "0x60064EC")]
    [Address(RVA = "0x147E9F0", Offset = "0x147D3F0", VA = "0x18147E9F0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064EC token=0x60064EC RVA=0x147E9F0");
    }

    [Token(Token = "0x60064ED")]
    [Address(RVA = "0x2088570", Offset = "0x2086F70", VA = "0x182088570", Slot = "14")]
    protected virtual void Validate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064ED token=0x60064ED RVA=0x2088570");
    }

    [Token(Token = "0x60064EE")]
    [Address(RVA = "0x20885C0", Offset = "0x2086FC0", VA = "0x1820885C0")]
    private void Validate(List<Collider> colliders, List<ColliderReporter> colliderReporters, bool inverse)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064EE token=0x60064EE RVA=0x20885C0");
    }

    [Token(Token = "0x60064F1")]
    [Address(RVA = "0x2088A70", Offset = "0x2087470", VA = "0x182088A70")]
    protected bool IsRightCollider(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064F1 token=0x60064F1 RVA=0x2088A70");
    }

    [Token(Token = "0x60064F2")]
    [Address(RVA = "0x2088D00", Offset = "0x2087700", VA = "0x182088D00")]
    internal static void SetSpectatingTargetRaidId(int raidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064F2 token=0x60064F2 RVA=0x2088D00");
    }

    [Token(Token = "0x60064F3")]
    [Address(RVA = "0x2088D40", Offset = "0x2087740", VA = "0x182088D40")]
    internal static ICharacterController GetTargetCharacterController(int raidId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064F3 token=0x60064F3 RVA=0x2088D40");
    }

    [Token(Token = "0x60064F4")]
    [Address(RVA = "0x2088F70", Offset = "0x2087970", VA = "0x182088F70")]
    internal void ResetSpectatorTriggerState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064F4 token=0x60064F4 RVA=0x2088F70");
    }

    [Token(Token = "0x60064F5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "15")]
    protected virtual void OnSpectatorTriggerStateReset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064F5 token=0x60064F5 RVA=0x6C2000");
    }

    [Token(Token = "0x60064F6")]
    [Address(RVA = "0x2089030", Offset = "0x2087A30", VA = "0x182089030", Slot = "16")]
    protected virtual void OnTriggerEnterEvent(ColliderReporter colliderReporter, Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064F6 token=0x60064F6 RVA=0x2089030");
    }

    [Token(Token = "0x60064F7")]
    [Address(RVA = "0x2089070", Offset = "0x2087A70", VA = "0x182089070")]
    private void OnTriggerEnterEvent(List<ColliderReporter> enteredColliders, ColliderReporter colliderReporter, Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064F7 token=0x60064F7 RVA=0x2089070");
    }

    [Token(Token = "0x60064F8")]
    [Address(RVA = "0x2089160", Offset = "0x2087B60", VA = "0x182089160", Slot = "17")]
    protected virtual void OnTriggerExitEvent(ColliderReporter colliderReporter, Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064F8 token=0x60064F8 RVA=0x2089160");
    }

    [Token(Token = "0x60064F9")]
    [Address(RVA = "0x20891A0", Offset = "0x2087BA0", VA = "0x1820891A0")]
    private void OnTriggerExitEvent(List<ColliderReporter> enteredColliders, ColliderReporter colliderReporter, Collider collider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064F9 token=0x60064F9 RVA=0x20891A0");
    }

    [Token(Token = "0x60064FA")]
    [Address(RVA = "0x1F17120", Offset = "0x1F15B20", VA = "0x181F17120", Slot = "18")]
    protected virtual void UpdateComponentsStatusOnUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064FA token=0x60064FA RVA=0x1F17120");
    }

    [Token(Token = "0x60064FB")]
    [Address(RVA = "0x20892A0", Offset = "0x2087CA0", VA = "0x1820892A0")]
    protected DisablerCullingObjectBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060064FB token=0x60064FB RVA=0x20892A0");
    }
}
