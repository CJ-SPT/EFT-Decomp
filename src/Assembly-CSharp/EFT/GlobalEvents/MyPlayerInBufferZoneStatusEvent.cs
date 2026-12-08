// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032AE")]
public class MyPlayerInBufferZoneStatusEvent : BaseEvent
{
    [Token(Token = "0x40105B9")]
    [FieldOffset(Offset = "0x18")]
    private bool _insideZone;

    [Token(Token = "0x40105BA")]
    [FieldOffset(Offset = "0x19")]
    private bool _afterReconnect;

    [Token(Token = "0x17003159")]
    public bool InsideZone
    {
        [Token(Token = "0x601335B")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        get
        {
            // Reimplemented token=0x0601335B nativeRVA=0x8BBC40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._insideZone;
        }
    }

    [Token(Token = "0x1700315A")]
    public bool AfterReconnect
    {
        [Token(Token = "0x601335C")]
        [Address(RVA = "0x10BAFC0", Offset = "0x10B99C0", VA = "0x1810BAFC0")]
        get
        {
            // Reimplemented token=0x0601335C nativeRVA=0x10BAFC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._afterReconnect;
        }
    }

    [Token(Token = "0x601335D")]
    [Address(RVA = "0x1222130", Offset = "0x1220B30", VA = "0x181222130")]
    public void Invoke(bool insideZone, bool afterReconnect = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601335D token=0x601335D RVA=0x1222130");
    }

    [Token(Token = "0x601335E")]
    [Address(RVA = "0x1222140", Offset = "0x1220B40", VA = "0x181222140", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601335E token=0x601335E RVA=0x1222140");
    }

    [Token(Token = "0x601335F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MyPlayerInBufferZoneStatusEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601335F token=0x601335F RVA=0x6C2000");
    }
}
