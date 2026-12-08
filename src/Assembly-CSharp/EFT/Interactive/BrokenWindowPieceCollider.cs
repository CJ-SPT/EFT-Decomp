// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x2003608")]
public sealed class BrokenWindowPieceCollider : MonoBehaviour, IPhysicsTriggerWithStay, IPhysicsTrigger
{
    [Token(Token = "0x40114E4")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<Vector3, Vector3> m_OnPlayerCollision;

    [Token(Token = "0x40114E5")]
    [FieldOffset(Offset = "0x28")]
    public BoxCollider Collider;

    [Token(Token = "0x40114E6")]
    [FieldOffset(Offset = "0x30")]
    private float _dontCheckUntil;

    [Token(Token = "0x1700364F")]
    public string Description
    {
        [Token(Token = "0x6014BA6")]
        [Address(RVA = "0x13D8430", Offset = "0x13D6E30", VA = "0x1813D8430", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BA6 token=0x6014BA6 RVA=0x13D8430"); }
    }

    [Token(Token = "0x1400041F")]
    public event Action<Vector3, Vector3> OnPlayerCollision
    {
        [Token(Token = "0x6014BA4")]
        [Address(RVA = "0x13D8210", Offset = "0x13D6C10", VA = "0x1813D8210")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BA4 token=0x6014BA4 RVA=0x13D8210"); }
        [Token(Token = "0x6014BA5")]
        [Address(RVA = "0x13D8320", Offset = "0x13D6D20", VA = "0x1813D8320")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BA5 token=0x6014BA5 RVA=0x13D8320"); }
    }

    [Token(Token = "0x6014BA7")]
    [Address(RVA = "0x13D8470", Offset = "0x13D6E70", VA = "0x1813D8470", Slot = "4")]
    private void IPhysicsTriggerWithStay_002EOnTriggerStayCustom(Collider enteredCollider, Collider triggerCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BA7 token=0x6014BA7 RVA=0x13D8470");
    }

    [Token(Token = "0x6014BA8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public void OnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BA8 token=0x6014BA8 RVA=0x6C2000");
    }

    [Token(Token = "0x6014BA9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void OnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BA9 token=0x6014BA9 RVA=0x6C2000");
    }

    [Token(Token = "0x6014BAA")]
    [Address(RVA = "0x1227C40", Offset = "0x1226640", VA = "0x181227C40")]
    public void UnsubscibeAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BAA token=0x6014BAA RVA=0x1227C40");
    }

    [Token(Token = "0x6014BAB")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public BrokenWindowPieceCollider()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BAB token=0x6014BAB RVA=0x6C3700");
    }

    [Token(Token = "0x6014BAC")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "7")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BAC token=0x6014BAC RVA=0x8209B0");
    }

    [Token(Token = "0x6014BAD")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "8")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BAD token=0x6014BAD RVA=0x820A50");
    }
}
