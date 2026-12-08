// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GlobalEvents;

[Token(Token = "0x2003299")]
public abstract class BaseEventFilter : MonoBehaviour
{
    [Token(Token = "0x401058E")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<BaseEventFilter, BaseEvent> m_OnFilterPassed;

    [Token(Token = "0x140003DA")]
    public event Action<BaseEventFilter, BaseEvent> OnFilterPassed
    {
        [Token(Token = "0x6013301")]
        [Address(RVA = "0x1220240", Offset = "0x121EC40", VA = "0x181220240")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013301 token=0x6013301 RVA=0x1220240"); }
        [Token(Token = "0x6013302")]
        [Address(RVA = "0x1220350", Offset = "0x121ED50", VA = "0x181220350")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013302 token=0x6013302 RVA=0x1220350"); }
    }

    [Token(Token = "0x6013303")]
    [Address(RVA = "0x1220460", Offset = "0x121EE60", VA = "0x181220460")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013303 token=0x6013303 RVA=0x1220460");
    }

    [Token(Token = "0x6013304")]
    [Address(RVA = "0x12205F0", Offset = "0x121EFF0", VA = "0x1812205F0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013304 token=0x6013304 RVA=0x12205F0");
    }

    [Token(Token = "0x6013305")]
    [Address(RVA = "0x12207F0", Offset = "0x121F1F0", VA = "0x1812207F0")]
    private void OnEventInvoked(BaseEvent invokedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013305 token=0x6013305 RVA=0x12207F0");
    }

    [Token(Token = "0x6013306")]
    protected abstract bool IsFilterPassed(BaseEvent eventToFilter);

    [Token(Token = "0x6013307")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected BaseEventFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013307 token=0x6013307 RVA=0x6C3700");
    }
}
