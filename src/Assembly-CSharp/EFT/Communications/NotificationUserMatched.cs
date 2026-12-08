// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x20023E6")]
public abstract class NotificationUserMatched : Notification
{
    [Token(Token = "0x400CC88")]
    [FieldOffset(Offset = "0x30")]
    public bool BlockExitButton;

    [Token(Token = "0x400CC89")]
    [FieldOffset(Offset = "0x34")]
    public int BlockExitButtonDuration;

    [Token(Token = "0x400CC8A")]
    [FieldOffset(Offset = "0x38")]
    public bool ShowConfirmationPopup;

    [Token(Token = "0x17002082")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E362")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E362 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x600E363")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    protected NotificationUserMatched()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E363 token=0x600E363 RVA=0xC9AB50");
    }
}
