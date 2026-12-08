// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x20023B1")]
public sealed class NotificationCustomizationUpdateRequired : Notification
{
    [Token(Token = "0x17002047")]
    public override string Description
    {
        [Token(Token = "0x600E2D7")]
        [Address(RVA = "0xC9AAB0", Offset = "0xC994B0", VA = "0x180C9AAB0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2D7 token=0x600E2D7 RVA=0xC9AAB0"); }
    }

    [Token(Token = "0x17002048")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E2D8")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E2D8 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600E2D9")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationCustomizationUpdateRequired()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E2D9 token=0x600E2D9 RVA=0xC9AB50");
    }
}
