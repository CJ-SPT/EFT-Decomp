// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.Binding;
using Il2CppDummyDll;

namespace ChatShared;

[Token(Token = "0x200109A")]
public class UpdatableFriendsInvitation : IUpdatable<UpdatableFriendsInvitation>
{
    [Token(Token = "0x400669C")]
    [FieldOffset(Offset = "0x10")]
    public string _id;

    [Token(Token = "0x400669D")]
    [FieldOffset(Offset = "0x18")]
    public UpdatableChatMember From;

    [Token(Token = "0x400669E")]
    [FieldOffset(Offset = "0x20")]
    public UpdatableChatMember To;

    [Token(Token = "0x400669F")]
    [FieldOffset(Offset = "0x28")]
    public double Date;

    [Token(Token = "0x40066A0")]
    [FieldOffset(Offset = "0x30")]
    public UpdatableChatMember Profile;

    [Token(Token = "0x40066A1")]
    [FieldOffset(Offset = "0x38")]
    public bool InputInvitation;

    [Token(Token = "0x6006E38")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public UpdatableFriendsInvitation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E38 token=0x6006E38 RVA=0x6C2000");
    }

    [Token(Token = "0x6006E39")]
    [Address(RVA = "0x21A3B10", Offset = "0x21A2510", VA = "0x1821A3B10")]
    public UpdatableFriendsInvitation(FriendsInvitation invitation, bool input)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E39 token=0x6006E39 RVA=0x21A3B10");
    }

    [Token(Token = "0x6006E3A")]
    [Address(RVA = "0x197B850", Offset = "0x197A250", VA = "0x18197B850", Slot = "4")]
    public bool Compare(UpdatableFriendsInvitation other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E3A token=0x6006E3A RVA=0x197B850");
    }

    [Token(Token = "0x6006E3B")]
    [Address(RVA = "0x21A3CB0", Offset = "0x21A26B0", VA = "0x1821A3CB0", Slot = "5")]
    public void UpdateFromAnotherItem(UpdatableFriendsInvitation other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006E3B token=0x6006E3B RVA=0x21A3CB0");
    }
}
