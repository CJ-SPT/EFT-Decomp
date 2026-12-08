// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using ChatShared;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023D7")]
public abstract class NotificationFriendsRequest : Notification
{
    [Token(Token = "0x400CC78")]
    [FieldOffset(Offset = "0x30")]
    private UpdatableChatMember _profile;

    [Token(Token = "0x400CC79")]
    [FieldOffset(Offset = "0x38")]
    private bool _showNotification;

    [Token(Token = "0x1700206B")]
    protected abstract HashSet<string> RequestsCache
    {
        [Token(Token = "0x600E339")]
        get;
    }

    [Token(Token = "0x1700206C")]
    public override bool ShowNotification
    {
        [Token(Token = "0x600E33A")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E33A nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._showNotification;
        }
    }

    [Token(Token = "0x1700206D")]
    [JsonProperty("profile")]
    public UpdatableChatMember Profile
    {
        [Token(Token = "0x600E33B")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600E33B nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._profile;
        }
        [Token(Token = "0x600E33C")]
        [Address(RVA = "0xC9CBD0", Offset = "0xC9B5D0", VA = "0x180C9CBD0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E33C token=0x600E33C RVA=0xC9CBD0"); }
    }

    [Token(Token = "0x600E33D")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    protected NotificationFriendsRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E33D token=0x600E33D RVA=0xC9AB50");
    }
}
