// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C35")]
public sealed class ProfileStatus
{
    [Token(Token = "0x400A4E6")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<EProfileStatus, HashSet<EProfileStatus>> _badTransitions;

    [Token(Token = "0x400A4E7")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("profileid")]
    public string profileid;

    [Token(Token = "0x400A4E8")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("profileToken")]
    public string profileToken;

    [Token(Token = "0x400A4E9")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("status")]
    public EProfileStatus status;

    [Token(Token = "0x400A4EA")]
    [FieldOffset(Offset = "0x24")]
    [JsonProperty("raidMode")]
    public ERaidMode raidMode;

    [Token(Token = "0x400A4EB")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("ip")]
    public string ip;

    [Token(Token = "0x400A4EC")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("port")]
    public int port;

    [Token(Token = "0x400A4ED")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("location")]
    public string location;

    [Token(Token = "0x400A4EE")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("sid")]
    public string sid;

    [Token(Token = "0x400A4EF")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("mode")]
    public string gameMode;

    [Token(Token = "0x400A4F0")]
    [FieldOffset(Offset = "0x50")]
    [JsonProperty("shortId")]
    public string shortId;

    [Token(Token = "0x600BB2D")]
    [Address(RVA = "0x8E7A50", Offset = "0x8E6450", VA = "0x1808E7A50")]
    public bool IsAppropriateStatusChange(EProfileStatus newValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB2D token=0x600BB2D RVA=0x8E7A50");
    }

    [Token(Token = "0x600BB2E")]
    [Address(RVA = "0x8E7B30", Offset = "0x8E6530", VA = "0x1808E7B30", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB2E token=0x600BB2E RVA=0x8E7B30");
    }

    [Token(Token = "0x600BB2F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ProfileStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB2F token=0x600BB2F RVA=0x6C2000");
    }

    [Token(Token = "0x600BB30")]
    [Address(RVA = "0x8E7EB0", Offset = "0x8E68B0", VA = "0x1808E7EB0")]
    static ProfileStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB30 token=0x600BB30 RVA=0x8E7EB0");
    }
}
