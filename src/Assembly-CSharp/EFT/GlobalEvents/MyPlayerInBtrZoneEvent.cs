// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032AD")]
public class MyPlayerInBtrZoneEvent : BaseEvent
{
    [Token(Token = "0x40105B8")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private bool InsideZone__BackingField;

    [Token(Token = "0x17003158")]
    public bool InsideZone
    {
        [Token(Token = "0x6013356")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013356 nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InsideZone__BackingField;
        }
        [Token(Token = "0x6013357")]
        [Address(RVA = "0x9624D0", Offset = "0x960ED0", VA = "0x1809624D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06013357 nativeRVA=0x9624D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.InsideZone__BackingField = value;
        }
    }

    [Token(Token = "0x6013358")]
    [Address(RVA = "0x121EF40", Offset = "0x121D940", VA = "0x18121EF40")]
    public void Invoke(bool insideZone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013358 token=0x6013358 RVA=0x121EF40");
    }

    [Token(Token = "0x6013359")]
    [Address(RVA = "0x8BC6C0", Offset = "0x8BB0C0", VA = "0x1808BC6C0", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013359 token=0x6013359 RVA=0x8BC6C0");
    }

    [Token(Token = "0x601335A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MyPlayerInBtrZoneEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601335A token=0x601335A RVA=0x6C2000");
    }
}
