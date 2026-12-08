// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.GlobalEvents;

[Token(Token = "0x20032BB")]
public class RaidAnnouncementTriggerEvent : BaseEvent
{
    [Token(Token = "0x40105D7")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private string AnnouncementId__BackingField;

    [Token(Token = "0x1700316E")]
    public string AnnouncementId
    {
        [Token(Token = "0x60133A6")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060133A6 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AnnouncementId__BackingField;
        }
        [Token(Token = "0x60133A7")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133A7 token=0x60133A7 RVA=0x759C30"); }
    }

    [Token(Token = "0x60133A8")]
    [Address(RVA = "0x121D1C0", Offset = "0x121BBC0", VA = "0x18121D1C0")]
    public void Invoke(string announcementId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133A8 token=0x60133A8 RVA=0x121D1C0");
    }

    [Token(Token = "0x60133A9")]
    [Address(RVA = "0x1222150", Offset = "0x1220B50", VA = "0x181222150", Slot = "7")]
    public override void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133A9 token=0x60133A9 RVA=0x1222150");
    }

    [Token(Token = "0x60133AA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public RaidAnnouncementTriggerEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060133AA token=0x60133AA RVA=0x6C2000");
    }
}
