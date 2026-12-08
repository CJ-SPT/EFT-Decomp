// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Interactive;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GlobalEvents;

[Token(Token = "0x200329C")]
public class DoorInteractingEventFilter : BaseEventFilter
{
    [Token(Token = "0x4010590")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Door _doorForTracking;

    [Token(Token = "0x4010591")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private bool _doorOpened;

    [Token(Token = "0x4010592")]
    [FieldOffset(Offset = "0x31")]
    [SerializeField]
    private bool _doorClosed;

    [Token(Token = "0x601330C")]
    [Address(RVA = "0x1220B10", Offset = "0x121F510", VA = "0x181220B10", Slot = "4")]
    protected override bool IsFilterPassed(BaseEvent eventToFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601330C token=0x601330C RVA=0x1220B10");
    }

    [Token(Token = "0x601330D")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public DoorInteractingEventFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601330D token=0x601330D RVA=0x6C3700");
    }
}
