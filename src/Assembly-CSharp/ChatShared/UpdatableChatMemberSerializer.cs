// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace ChatShared;

[Token(Token = "0x200107F")]
public class UpdatableChatMemberSerializer : ChatRoomMember, ISerializer<UpdatableChatMember>
{
    [Serializable]
    [Token(Token = "0x2001080")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4006606")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4006607")]
        [FieldOffset(Offset = "0x8")]
        public static Func<string, UpdatableChatMember> _003C_003E9__1_0;

        [Token(Token = "0x6006DB2")]
        [Address(RVA = "0x219A390", Offset = "0x2198D90", VA = "0x18219A390")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DB2 token=0x6006DB2 RVA=0x219A390");
        }

        [Token(Token = "0x6006DB3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DB3 token=0x6006DB3 RVA=0x6C2000");
        }

        [Token(Token = "0x6006DB4")]
        [Address(RVA = "0x219A430", Offset = "0x2198E30", VA = "0x18219A430")]
        internal UpdatableChatMember _003CEFT_002EISerializer_003CChatShared_002EUpdatableChatMember_003E_002EDeserialize_003Eb__1_0(
            string id
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DB4 token=0x6006DB4 RVA=0x219A430");
        }
    }

    [Token(Token = "0x4006605")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("pinned")]
    public bool? pinned;

    [Token(Token = "0x6006DAF")]
    [Address(RVA = "0x219A170", Offset = "0x2198B70", VA = "0x18219A170", Slot = "4")]
    private UpdatableChatMember EFT_002EISerializer_003CChatShared_002EUpdatableChatMember_003E_002EDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DAF token=0x6006DAF RVA=0x219A170");
    }

    [Token(Token = "0x6006DB0")]
    [Address(RVA = "0x219A350", Offset = "0x2198D50", VA = "0x18219A350", Slot = "5")]
    public object Serialize(UpdatableChatMember t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DB0 token=0x6006DB0 RVA=0x219A350");
    }

    [Token(Token = "0x6006DB1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public UpdatableChatMemberSerializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DB1 token=0x6006DB1 RVA=0x6C2000");
    }
}
