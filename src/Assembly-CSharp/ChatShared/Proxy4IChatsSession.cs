// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Common;
using Comfort.Communication;
using Il2CppDummyDll;

namespace ChatShared;

[Token(Token = "0x2001074")]
public sealed class Proxy4IChatsSession : Proxy4Interface<IChatsSession>, IChatsSession
{
    [Token(Token = "0x6006D98")]
    [Address(RVA = "0x2199340", Offset = "0x2197D40", VA = "0x182199340")]
    public static Proxy4IChatsSession Create(Delegate[] delegates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D98 token=0x6006D98 RVA=0x2199340");
    }

    [Token(Token = "0x6006D99")]
    [Address(RVA = "0x21993C0", Offset = "0x2197DC0", VA = "0x1821993C0")]
    private Proxy4IChatsSession(Delegate[] delegates)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D99 token=0x6006D99 RVA=0x21993C0");
    }

    [Token(Token = "0x6006D9A")]
    [Address(RVA = "0x2199410", Offset = "0x2197E10", VA = "0x182199410")]
    public Proxy4IChatsSession(Delegate[] delegates, object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D9A token=0x6006D9A RVA=0x2199410");
    }

    [Token(Token = "0x6006D9B")]
    [Address(RVA = "0x2199470", Offset = "0x2197E70", VA = "0x182199470", Slot = "4")]
    private void ChatShared_002EIChatsSession_002EStart(IChatMember member, Callback<IChatHandle, ChatInfo> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D9B token=0x6006D9B RVA=0x2199470");
    }

    [Token(Token = "0x6006D9C")]
    [Address(RVA = "0x21995C0", Offset = "0x2197FC0", VA = "0x1821995C0", Slot = "5")]
    private void ChatShared_002EIChatsSession_002EStart(IChatMember member, string chatId, Callback<IChatHandle, ChatInfo> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D9C token=0x6006D9C RVA=0x21995C0");
    }

    [Token(Token = "0x6006D9D")]
    [Address(RVA = "0x2199750", Offset = "0x2198150", VA = "0x182199750", Slot = "6")]
    private void ChatShared_002EIChatsSession_002EClose(Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D9D token=0x6006D9D RVA=0x2199750");
    }

    [Token(Token = "0x6006D9E")]
    [Address(RVA = "0x2199850", Offset = "0x2198250", VA = "0x182199850", Slot = "7")]
    private void ChatShared_002EIChatsSession_002EBan(string profileId, TimeSpan timeSpan, string description, Callback<DateTime> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D9E token=0x6006D9E RVA=0x2199850");
    }

    [Token(Token = "0x6006D9F")]
    [Address(RVA = "0x2199A50", Offset = "0x2198450", VA = "0x182199A50", Slot = "8")]
    private void ChatShared_002EIChatsSession_002EUnban(string profileId, string description, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006D9F token=0x6006D9F RVA=0x2199A50");
    }
}
