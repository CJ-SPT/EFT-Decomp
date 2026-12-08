// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200087C")]
public class PhysicsTriggerHandler : MonoBehaviour, IPhysicsTrigger
{
    [Token(Token = "0x400313B")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<Collider> m_OnTriggerEnter;

    [Token(Token = "0x400313C")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<Collider> m_OnTriggerExit;

    [Token(Token = "0x400313D")]
    [FieldOffset(Offset = "0x30")]
    public Collider trigger;

    [Token(Token = "0x170009C0")]
    public string Description
    {
        [Token(Token = "0x6003C2D")]
        [Address(RVA = "0x1CC47C0", Offset = "0x1CC31C0", VA = "0x181CC47C0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C2D token=0x6003C2D RVA=0x1CC47C0"); }
    }

    [Token(Token = "0x140000A8")]
    public event Action<Collider> OnTriggerEnter
    {
        [Token(Token = "0x6003C2E")]
        [Address(RVA = "0x1CC4800", Offset = "0x1CC3200", VA = "0x181CC4800")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C2E token=0x6003C2E RVA=0x1CC4800"); }
        [Token(Token = "0x6003C2F")]
        [Address(RVA = "0x1CC4910", Offset = "0x1CC3310", VA = "0x181CC4910")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C2F token=0x6003C2F RVA=0x1CC4910"); }
    }

    [Token(Token = "0x140000A9")]
    public event Action<Collider> OnTriggerExit
    {
        [Token(Token = "0x6003C30")]
        [Address(RVA = "0x1CC4A20", Offset = "0x1CC3420", VA = "0x181CC4A20")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C30 token=0x6003C30 RVA=0x1CC4A20"); }
        [Token(Token = "0x6003C31")]
        [Address(RVA = "0x1CC4B30", Offset = "0x1CC3530", VA = "0x181CC4B30")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C31 token=0x6003C31 RVA=0x1CC4B30"); }
    }

    [Token(Token = "0x6003C32")]
    [Address(RVA = "0x1CC4C40", Offset = "0x1CC3640", VA = "0x181CC4C40")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C32 token=0x6003C32 RVA=0x1CC4C40");
    }

    [Token(Token = "0x6003C33")]
    [Address(RVA = "0x1CC4D80", Offset = "0x1CC3780", VA = "0x181CC4D80", Slot = "4")]
    private void IPhysicsTrigger_002EOnTriggerEnter(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C33 token=0x6003C33 RVA=0x1CC4D80");
    }

    [Token(Token = "0x6003C34")]
    [Address(RVA = "0x1CC4E50", Offset = "0x1CC3850", VA = "0x181CC4E50", Slot = "5")]
    private void IPhysicsTrigger_002EOnTriggerExit(Collider col)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C34 token=0x6003C34 RVA=0x1CC4E50");
    }

    [Token(Token = "0x6003C35")]
    [Address(RVA = "0x1CC4F20", Offset = "0x1CC3920", VA = "0x181CC4F20")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C35 token=0x6003C35 RVA=0x1CC4F20");
    }

    [Token(Token = "0x6003C36")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public PhysicsTriggerHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C36 token=0x6003C36 RVA=0x6C3700");
    }

    [Token(Token = "0x6003C37")]
    [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "6")]
    private bool IPhysicsTrigger_002Eget_enabled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C37 token=0x6003C37 RVA=0x8209B0");
    }

    [Token(Token = "0x6003C38")]
    [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "7")]
    private void IPhysicsTrigger_002Eset_enabled(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C38 token=0x6003C38 RVA=0x820A50");
    }
}
