// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20021BE")]
public class UpdateEftStatusEvent : BaseEvent
{
    [Token(Token = "0x400C25A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public EEftStatus Status;

    [Token(Token = "0x400C25B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public IReadOnlyDictionary<EEftStatusVariable, string> AdditionalData;

    [Token(Token = "0x600D9F5")]
    [Address(RVA = "0xBC8270", Offset = "0xBC6C70", VA = "0x180BC8270")]
    public void Invoke(EEftStatus status, [Optional] IReadOnlyDictionary<EEftStatusVariable, string> data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9F5 token=0x600D9F5 RVA=0xBC8270");
    }

    [Token(Token = "0x600D9F6")]
    [Address(RVA = "0xBC82D0", Offset = "0xBC6CD0", VA = "0x180BC82D0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9F6 token=0x600D9F6 RVA=0xBC82D0");
    }

    [Token(Token = "0x600D9F7")]
    [Address(RVA = "0xBC8330", Offset = "0xBC6D30", VA = "0x180BC8330")]
    private bool IsSame(EEftStatus status, IReadOnlyDictionary<EEftStatusVariable, string> data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9F7 token=0x600D9F7 RVA=0xBC8330");
    }

    [Token(Token = "0x600D9F8")]
    [Address(RVA = "0xBC86D0", Offset = "0xBC70D0", VA = "0x180BC86D0")]
    public bool IsSame(UpdateEftStatusEvent other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9F8 token=0x600D9F8 RVA=0xBC86D0");
    }

    [Token(Token = "0x600D9F9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public UpdateEftStatusEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D9F9 token=0x600D9F9 RVA=0x6C2000");
    }
}
