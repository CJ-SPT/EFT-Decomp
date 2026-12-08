// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace ChatShared;

[Token(Token = "0x2001078")]
public class FriendsInvitationSerializer : ISerializer<FriendsInvitation>
{
    [Serializable]
    [Token(Token = "0x2001079")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x40065E4")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x40065E5")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, UpdatableChatMember> _003C_003E9__5_0;

        [Token(Token = "0x40065E6")]
        [FieldOffset(Offset = "0x10")]
        public static Func<string, UpdatableChatMember> _003C_003E9__5_1;

        [Token(Token = "0x6006DA6")]
        [Address(RVA = "0x219A010", Offset = "0x2198A10", VA = "0x18219A010")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DA6 token=0x6006DA6 RVA=0x219A010");
        }

        [Token(Token = "0x6006DA7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DA7 token=0x6006DA7 RVA=0x6C2000");
        }

        [Token(Token = "0x6006DA8")]
        [Address(RVA = "0x219A0B0", Offset = "0x2198AB0", VA = "0x18219A0B0")]
        internal UpdatableChatMember _003CDeserialize_003Eb__5_0(string id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DA8 token=0x6006DA8 RVA=0x219A0B0");
        }

        [Token(Token = "0x6006DA9")]
        [Address(RVA = "0x219A110", Offset = "0x2198B10", VA = "0x18219A110")]
        internal UpdatableChatMember _003CDeserialize_003Eb__5_1(string id)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DA9 token=0x6006DA9 RVA=0x219A110");
        }
    }

    [Token(Token = "0x40065DF")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("_id")]
    public string _id;

    [Token(Token = "0x40065E0")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("from")]
    public string from;

    [Token(Token = "0x40065E1")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("to")]
    public string to;

    [Token(Token = "0x40065E2")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("date")]
    public double date;

    [Token(Token = "0x40065E3")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("profile")]
    public UpdatableChatMember profile;

    [Token(Token = "0x6006DA3")]
    [Address(RVA = "0x2199BE0", Offset = "0x21985E0", VA = "0x182199BE0", Slot = "4")]
    public FriendsInvitation Deserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DA3 token=0x6006DA3 RVA=0x2199BE0");
    }

    [Token(Token = "0x6006DA4")]
    [Address(RVA = "0x2199FD0", Offset = "0x21989D0", VA = "0x182199FD0", Slot = "5")]
    public object Serialize(FriendsInvitation t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DA4 token=0x6006DA4 RVA=0x2199FD0");
    }

    [Token(Token = "0x6006DA5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FriendsInvitationSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DA5 token=0x6006DA5 RVA=0x6C2000");
    }
}
