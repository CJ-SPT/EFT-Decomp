// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x200328D")]
public class BufferInnerZoneStatusEvent : BaseEvent
{
    [Token(Token = "0x200328E")]
    public enum EZoneState
    {
        [Token(Token = "0x401057F")]
        None,

        [Token(Token = "0x4010580")]
        Common,

        [Token(Token = "0x4010581")]
        KickSoon,

        [Token(Token = "0x4010582")]
        DisabledAfterZryachiyKilled,

        [Token(Token = "0x4010583")]
        DisabledAfterPlayerKilled,

        [Token(Token = "0x4010584")]
        TimeEndingWarning,

        [Token(Token = "0x4010585")]
        CantShowTimeEndingWarning,
    }

    [Token(Token = "0x401057D")]
    [FieldOffset(Offset = "0x18")]
    private EZoneState _zoneState;

    [Token(Token = "0x17003144")]
    public EZoneState ZoneState
    {
        [Token(Token = "0x60132E2")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0")]
        get
        {
            // Reimplemented token=0x060132E2 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._zoneState;
        }
    }

    [Token(Token = "0x60132E3")]
    [Address(RVA = "0x121E840", Offset = "0x121D240", VA = "0x18121E840")]
    public void Invoke(EZoneState zoneState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132E3 token=0x60132E3 RVA=0x121E840");
    }

    [Token(Token = "0x60132E4")]
    [Address(RVA = "0x121E910", Offset = "0x121D310", VA = "0x18121E910", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132E4 token=0x60132E4 RVA=0x121E910");
    }

    [Token(Token = "0x60132E5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BufferInnerZoneStatusEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060132E5 token=0x60132E5 RVA=0x6C2000");
    }
}
