// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using EFT;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace ChatShared;

[Token(Token = "0x200107B")]
[Obfuscation(Exclude = true)]
public class ChatRoomMember
{
    [Token(Token = "0x200107C")]
    public class MemberInfo
    {
        [Token(Token = "0x40065ED")]
        [FieldOffset(Offset = "0x10")]
        public string Nickname;

        [Token(Token = "0x40065EE")]
        [FieldOffset(Offset = "0x18")]
        public EChatMemberSide Side;

        [Token(Token = "0x40065EF")]
        [FieldOffset(Offset = "0x1C")]
        public int Level;

        [Token(Token = "0x40065F0")]
        [FieldOffset(Offset = "0x20")]
        public int PrestigeLevel;

        [Token(Token = "0x40065F1")]
        [FieldOffset(Offset = "0x24")]
        public EGameMode PrestigeGameMode;

        [Token(Token = "0x40065F2")]
        [FieldOffset(Offset = "0x28")]
        public EMemberCategory MemberCategory;

        [Token(Token = "0x40065F3")]
        [FieldOffset(Offset = "0x2C")]
        public EMemberCategory SelectedMemberCategory;

        [Token(Token = "0x40065F4")]
        [FieldOffset(Offset = "0x30")]
        public DateTime GlobalMuteTime;

        [Token(Token = "0x6006DAC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MemberInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DAC token=0x6006DAC RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40065EA")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("_id")]
    public string Id;

    [Token(Token = "0x40065EB")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("aid")]
    public string Aid;

    [Token(Token = "0x40065EC")]
    [FieldOffset(Offset = "0x20")]
    public MemberInfo Info;

    [Token(Token = "0x6006DAB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ChatRoomMember()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006DAB token=0x6006DAB RVA=0x6C2000");
    }
}
