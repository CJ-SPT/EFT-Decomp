// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x20023CA")]
public sealed class NotificationUserStatusChanged : Notification
{
    [Token(Token = "0x400CC5F")]
    [FieldOffset(Offset = "0x30")]
    public ProfileStatus Status;

    [Token(Token = "0x17002057")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E318")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E318 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002058")]
    public override string Description
    {
        [Token(Token = "0x600E319")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E319 token=0x600E319 RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x600E31A")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationUserStatusChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E31A token=0x600E31A RVA=0xC9AB50");
    }
}
