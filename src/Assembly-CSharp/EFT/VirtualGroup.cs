// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001D4A")]
public class VirtualGroup
{
    [Token(Token = "0x2001D4B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x400ABC6")]
        [FieldOffset(Offset = "0x10")]
        public BaseSpeaker speaker;

        [Token(Token = "0x600C0C1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0C1 token=0x600C0C1 RVA=0x6C2000");
        }

        [Token(Token = "0x600C0C2")]
        [Address(RVA = "0x967400", Offset = "0x965E00", VA = "0x180967400")]
        internal bool _003COnPhraseToldInGroup_003Eb__0(Player member)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0C2 token=0x600C0C2 RVA=0x967400");
        }
    }

    [Token(Token = "0x400ABC2")]
    [FieldOffset(Offset = "0x10")]
    public string GroupId;

    [Token(Token = "0x400ABC3")]
    [FieldOffset(Offset = "0x18")]
    public List<Player> Members;

    [Token(Token = "0x400ABC4")]
    [FieldOffset(Offset = "0x20")]
    public List<Blocker> Blockers;

    [Token(Token = "0x400ABC5")]
    [FieldOffset(Offset = "0x28")]
    public Action<EPhraseTrigger, VirtualGroup, BaseSpeaker> OnEvent;

    [Token(Token = "0x600C0BE")]
    [Address(RVA = "0x966B50", Offset = "0x965550", VA = "0x180966B50")]
    public ETagStatus GetGroupStatus(BaseSpeaker speaker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0BE token=0x600C0BE RVA=0x966B50");
    }

    [Token(Token = "0x600C0BF")]
    [Address(RVA = "0x966F80", Offset = "0x965980", VA = "0x180966F80")]
    public void OnPhraseToldInGroup(EPhraseTrigger @event, TaggedClip clip, TagBank bankPlayed, BaseSpeaker speaker)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0BF token=0x600C0BF RVA=0x966F80");
    }

    [Token(Token = "0x600C0C0")]
    [Address(RVA = "0x9672A0", Offset = "0x965CA0", VA = "0x1809672A0")]
    public VirtualGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C0C0 token=0x600C0C0 RVA=0x9672A0");
    }
}
