// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Communications;

[Token(Token = "0x20023D8")]
public sealed class NotificationNewFriendsRequest : NotificationFriendsRequest
{
    [Token(Token = "0x400CC7A")]
    [FieldOffset(Offset = "0x0")]
    private static readonly HashSet<string> _requestsCache;

    [Token(Token = "0x400CC7B")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("_id")]
    public string Id;

    [Token(Token = "0x1700206E")]
    public override ENotificationIconType Icon
    {
        [Token(Token = "0x600E33E")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E33E token=0x600E33E RVA=0x90B070"); }
    }

    [Token(Token = "0x1700206F")]
    public override string Description
    {
        [Token(Token = "0x600E33F")]
        [Address(RVA = "0xC9CCB0", Offset = "0xC9B6B0", VA = "0x180C9CCB0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E33F token=0x600E33F RVA=0xC9CCB0"); }
    }

    [Token(Token = "0x17002070")]
    protected override HashSet<string> RequestsCache
    {
        [Token(Token = "0x600E340")]
        [Address(RVA = "0xC9CD80", Offset = "0xC9B780", VA = "0x180C9CD80", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E340 token=0x600E340 RVA=0xC9CD80"); }
    }

    [Token(Token = "0x600E341")]
    [Address(RVA = "0xC9AB50", Offset = "0xC99550", VA = "0x180C9AB50")]
    public NotificationNewFriendsRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E341 token=0x600E341 RVA=0xC9AB50");
    }

    [Token(Token = "0x600E342")]
    [Address(RVA = "0xC9CDE0", Offset = "0xC9B7E0", VA = "0x180C9CDE0")]
    static NotificationNewFriendsRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E342 token=0x600E342 RVA=0xC9CDE0");
    }
}
