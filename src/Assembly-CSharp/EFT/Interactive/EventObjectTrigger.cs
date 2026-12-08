// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035DB")]
public class EventObjectTrigger : MonoBehaviour, IPhysicsTrigger
{
    [Token(Token = "0x40113EC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private EventObject _object;

    [Token(Token = "0x40113ED")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool Inside__BackingField;

    [Token(Token = "0x1700362E")]
    public bool Inside
    {
        [Token(Token = "0x6014ACB")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06014ACB nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Inside__BackingField;
        }
        [Token(Token = "0x6014ACC")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06014ACC nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Inside__BackingField = value;
        }
    }

    [Token(Token = "0x1700362F")]
    public string Description
    {
        [Token(Token = "0x6014ACF")]
        [Address(RVA = "0x13C1AB0", Offset = "0x13C04B0", VA = "0x1813C1AB0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ACF token=0x6014ACF RVA=0x13C1AB0"); }
    }

    [Token(Token = "0x6014ACD")]
    [Address(RVA = "0x13C1970", Offset = "0x13C0370", VA = "0x1813C1970", Slot = "4")]
    public void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ACD token=0x6014ACD RVA=0x13C1970");
    }

    [Token(Token = "0x6014ACE")]
    [Address(RVA = "0x13C19F0", Offset = "0x13C03F0", VA = "0x1813C19F0", Slot = "5")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014ACE token=0x6014ACE RVA=0x13C19F0");
    }

    [Token(Token = "0x6014AD0")]
    [Address(RVA = "0x13C1B70", Offset = "0x13C0570", VA = "0x1813C1B70")]
    private bool IsValid(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AD0 token=0x6014AD0 RVA=0x13C1B70");
    }

    [Token(Token = "0x6014AD1")]
    [Address(RVA = "0x13C1D60", Offset = "0x13C0760", VA = "0x1813C1D60")]
    private static bool TryGetPlayer(Collider col, out Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AD1 token=0x6014AD1 RVA=0x13C1D60");
    }

    [Token(Token = "0x6014AD2")]
    [Address(RVA = "0x13C1EF0", Offset = "0x13C08F0", VA = "0x1813C1EF0")]
    private static bool IsLocalPlayer(Collider col, out Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AD2 token=0x6014AD2 RVA=0x13C1EF0");
    }

    [Token(Token = "0x6014AD3")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public EventObjectTrigger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AD3 token=0x6014AD3 RVA=0x6C3700");
    }

    [Token(Token = "0x6014AD4")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AD4 token=0x6014AD4 RVA=0x8209B0");
    }

    [Token(Token = "0x6014AD5")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014AD5 token=0x6014AD5 RVA=0x820A50");
    }
}
