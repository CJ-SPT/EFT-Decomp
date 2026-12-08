// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.GlobalEvents;
using Il2CppDummyDll;

namespace CommonAssets.Scripts.GlobalEventsSystem;

[Token(Token = "0x2001560")]
public class TimelineSignalEmitEvent : BaseEvent
{
    [Token(Token = "0x40081E5")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string SignalID__BackingField;

    [Token(Token = "0x17001437")]
    public string SignalID
    {
        [Token(Token = "0x6008A73")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06008A73 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SignalID__BackingField;
        }
        [Token(Token = "0x6008A74")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A74 token=0x6008A74 RVA=0x759C30"); }
    }

    [Token(Token = "0x6008A75")]
    [Address(RVA = "0x121D1C0", Offset = "0x121BBC0", VA = "0x18121D1C0")]
    public void Invoke(string signalID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A75 token=0x6008A75 RVA=0x121D1C0");
    }

    [Token(Token = "0x6008A76")]
    [Address(RVA = "0x1222150", Offset = "0x1220B50", VA = "0x181222150", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A76 token=0x6008A76 RVA=0x1222150");
    }

    [Token(Token = "0x6008A77")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TimelineSignalEmitEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A77 token=0x6008A77 RVA=0x6C2000");
    }
}
