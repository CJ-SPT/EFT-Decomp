// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using ChatShared;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023D5")]
public sealed class NotificationChatMessageReceived : Notification
{
    [Token(Token = "0x400CC74")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("dialogId")]
    public string DialogueId;

    [Token(Token = "0x400CC75")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("message")]
    public DialogueChatMessage Message;

    [Token(Token = "0x400CC76")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("EventId")]
    public string EventId;

    [Token(Token = "0x17002068")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E334")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E334 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002069")]
    public override string Description
    {
        [Token(Token = "0x600E335")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E335 token=0x600E335 RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x600E336")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationChatMessageReceived()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E336 token=0x600E336 RVA=0xC9AB50");
    }
}
