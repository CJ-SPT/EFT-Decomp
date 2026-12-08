// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200353F")]
[RequireComponent(typeof(Collider))]
public abstract class DamageTrigger : MonoBehaviour, IPhysicsTriggerWithStay, IPhysicsTrigger
{
    [Token(Token = "0x4011088")]
    [FieldOffset(Offset = "0x20")]
    private Collider _collider;

    [Token(Token = "0x4011089")]
    [FieldOffset(Offset = "0x28")]
    private Bounds _bounds;

    [Token(Token = "0x401108A")]
    [FieldOffset(Offset = "0x40")]
    private Collider[] _bodyParts;

    [Token(Token = "0x401108B")]
    [FieldOffset(Offset = "0x48")]
    private Dictionary<Player, int> _playersAnimatorSyncCooldown;

    [Token(Token = "0x401108C")]
    [FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x1700353F")]
    public virtual string Description
    {
        [Token(Token = "0x6014667")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014667 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x17003540")]
    protected abstract bool IsStatic
    {
        [Token(Token = "0x6014668")]
        get;
    }

    [Token(Token = "0x17003541")]
    protected Collider Collider
    {
        [Token(Token = "0x6014669")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06014669 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._collider;
        }
    }

    [Token(Token = "0x601466A")]
    [Address(RVA = "0x1376A30", Offset = "0x1375430", VA = "0x181376A30")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601466A token=0x601466A RVA=0x1376A30");
    }

    [Token(Token = "0x601466B")]
    [Address(RVA = "0x1376B10", Offset = "0x1375510", VA = "0x181376B10")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601466B token=0x601466B RVA=0x1376B10");
    }

    [Token(Token = "0x601466C")]
    [Address(RVA = "0x1376B20", Offset = "0x1375520", VA = "0x181376B20")]
    private void UpdateBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601466C token=0x601466C RVA=0x1376B20");
    }

    [Token(Token = "0x601466D")]
    [Address(RVA = "0x1376BA0", Offset = "0x13755A0", VA = "0x181376BA0", Slot = "5")]
    public void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601466D token=0x601466D RVA=0x1376BA0");
    }

    [Token(Token = "0x601466E")]
    [Address(RVA = "0x1376CD0", Offset = "0x13756D0", VA = "0x181376CD0", Slot = "6")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601466E token=0x601466E RVA=0x1376CD0");
    }

    [Token(Token = "0x601466F")]
    [Address(RVA = "0x1376D80", Offset = "0x1375780", VA = "0x181376D80", Slot = "4")]
    private void IPhysicsTriggerWithStay_002EOnTriggerStayCustom(Collider enteredCollider, Collider triggerCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601466F token=0x601466F RVA=0x1376D80");
    }

    [Token(Token = "0x6014670")]
    protected abstract void ProceedDamage(IObserverToPlayerBridge player, BodyPartCollider bodyPart);

    [Token(Token = "0x6014671")]
    protected abstract void AddPenalty(IObserverToPlayerBridge player);

    [Token(Token = "0x6014672")]
    protected abstract void RemovePenalty(IObserverToPlayerBridge player);

    [Token(Token = "0x6014673")]
    protected abstract void PlaySound(Collider playerCollider, bool useOcclusion = false);

    [Token(Token = "0x6014674")]
    [Address(RVA = "0x13772B0", Offset = "0x1375CB0", VA = "0x1813772B0")]
    protected DamageTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014674 token=0x6014674 RVA=0x13772B0");
    }

    [Token(Token = "0x6014675")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "7")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014675 token=0x6014675 RVA=0x8209B0");
    }

    [Token(Token = "0x6014676")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "8")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014676 token=0x6014676 RVA=0x820A50");
    }
}
