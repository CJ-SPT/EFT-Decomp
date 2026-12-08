// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003612")]
[RequireComponent(typeof(Collider))]
public class ColliderReporter : MonoBehaviour, IPhysicsTrigger
{
    [Token(Token = "0x401150C")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<ColliderReporter, Collider> m_OnTriggerEnterEvent;

    [Token(Token = "0x401150D")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<ColliderReporter, Collider> m_OnTriggerExitEvent;

    [Token(Token = "0x401150E")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Collider Collider__BackingField;

    [NonSerialized]
    [Token(Token = "0x401150F")]
    [FieldOffset(Offset = "0x38")]
    public List<MonoBehaviour> Owners;

    [NonSerialized]
    [Token(Token = "0x4011510")]
    [FieldOffset(Offset = "0x40")]
    public bool IsInverse;

    [NonSerialized]
    [Token(Token = "0x4011511")]
    [FieldOffset(Offset = "0x41")]
    public bool Entered;

    [Token(Token = "0x4011512")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x17003651")]
    public Collider Collider
    {
        [Token(Token = "0x6014BE0")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014BE0 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Collider__BackingField;
        }
        [Token(Token = "0x6014BE1")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BE1 token=0x6014BE1 RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17003652")]
    public string Description
    {
        [Token(Token = "0x6014BE2")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014BE2 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Description__BackingField;
        }
    }

    [Token(Token = "0x14000420")]
    public event Action<ColliderReporter, Collider> OnTriggerEnterEvent
    {
        [Token(Token = "0x6014BDC")]
        [Address(RVA = "0x13FD6E0", Offset = "0x13FC0E0", VA = "0x1813FD6E0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BDC token=0x6014BDC RVA=0x13FD6E0"); }
        [Token(Token = "0x6014BDD")]
        [Address(RVA = "0x13FD7F0", Offset = "0x13FC1F0", VA = "0x1813FD7F0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BDD token=0x6014BDD RVA=0x13FD7F0"); }
    }

    [Token(Token = "0x14000421")]
    public event Action<ColliderReporter, Collider> OnTriggerExitEvent
    {
        [Token(Token = "0x6014BDE")]
        [Address(RVA = "0x13FD900", Offset = "0x13FC300", VA = "0x1813FD900")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BDE token=0x6014BDE RVA=0x13FD900"); }
        [Token(Token = "0x6014BDF")]
        [Address(RVA = "0x13FDA10", Offset = "0x13FC410", VA = "0x1813FDA10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BDF token=0x6014BDF RVA=0x13FDA10"); }
    }

    [Token(Token = "0x6014BE3")]
    [Address(RVA = "0x13FDB20", Offset = "0x13FC520", VA = "0x1813FDB20")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BE3 token=0x6014BE3 RVA=0x13FDB20");
    }

    [Token(Token = "0x6014BE4")]
    [Address(RVA = "0x13FDBB0", Offset = "0x13FC5B0", VA = "0x1813FDBB0", Slot = "4")]
    public void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BE4 token=0x6014BE4 RVA=0x13FDBB0");
    }

    [Token(Token = "0x6014BE5")]
    [Address(RVA = "0x13FDBE0", Offset = "0x13FC5E0", VA = "0x1813FDBE0", Slot = "5")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BE5 token=0x6014BE5 RVA=0x13FDBE0");
    }

    [Token(Token = "0x6014BE6")]
    [Address(RVA = "0x13FDC10", Offset = "0x13FC610", VA = "0x1813FDC10")]
    public void AddOwner(MonoBehaviour disablerCullingObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BE6 token=0x6014BE6 RVA=0x13FDC10");
    }

    [Token(Token = "0x6014BE7")]
    [Address(RVA = "0x13FDD20", Offset = "0x13FC720", VA = "0x1813FDD20")]
    public void RemoveOwner(MonoBehaviour disablerCullingObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BE7 token=0x6014BE7 RVA=0x13FDD20");
    }

    [Token(Token = "0x6014BE8")]
    [Address(RVA = "0x13FDD80", Offset = "0x13FC780", VA = "0x1813FDD80")]
    [Conditional("UNITY_EDITOR")]
    private void NullChecks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BE8 token=0x6014BE8 RVA=0x13FDD80");
    }

    [Token(Token = "0x6014BE9")]
    [Address(RVA = "0x13FDF20", Offset = "0x13FC920", VA = "0x1813FDF20")]
    public ColliderReporter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BE9 token=0x6014BE9 RVA=0x13FDF20");
    }

    [Token(Token = "0x6014BEA")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BEA token=0x6014BEA RVA=0x8209B0");
    }

    [Token(Token = "0x6014BEB")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BEB token=0x6014BEB RVA=0x820A50");
    }
}
