// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.GlobalEvents;

[Token(Token = "0x200329D")]
public class FinalExitZoneInitAnnouncerEventFilter : BaseEventFilter
{
    [Token(Token = "0x4010593")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _timeToRaidEndMS;

    [Token(Token = "0x4010594")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private bool _triggerOnce;

    [Token(Token = "0x4010595")]
    [FieldOffset(Offset = "0x2D")]
    private bool _hasTriggered;

    [Token(Token = "0x601330E")]
    [Address(RVA = "0x1220CF0", Offset = "0x121F6F0", VA = "0x181220CF0", Slot = "4")]
    protected override bool IsFilterPassed(BaseEvent eventToFilter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601330E token=0x601330E RVA=0x1220CF0");
    }

    [Token(Token = "0x601330F")]
    [Address(RVA = "0x1220E00", Offset = "0x121F800", VA = "0x181220E00")]
    public FinalExitZoneInitAnnouncerEventFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601330F token=0x601330F RVA=0x1220E00");
    }
}
