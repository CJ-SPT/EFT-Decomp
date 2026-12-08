// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace JsonType;

[Token(Token = "0x2001432")]
public sealed class LoginDataResponse
{
    [Token(Token = "0x4007ACA")]
    [FieldOffset(Offset = "0x10")]
    public bool queued;

    [Token(Token = "0x4007ACB")]
    [FieldOffset(Offset = "0x18")]
    public double banTime;

    [Token(Token = "0x4007ACC")]
    [FieldOffset(Offset = "0x20")]
    public string hash;

    [Token(Token = "0x4007ACD")]
    [FieldOffset(Offset = "0x28")]
    public string lang;

    [Token(Token = "0x4007ACE")]
    [FieldOffset(Offset = "0x30")]
    public string aid;

    [Token(Token = "0x4007ACF")]
    [FieldOffset(Offset = "0x38")]
    public string token;

    [Token(Token = "0x4007AD0")]
    [FieldOffset(Offset = "0x40")]
    public string taxonomy;

    [Token(Token = "0x4007AD1")]
    [FieldOffset(Offset = "0x48")]
    public string activeProfileId;

    [Token(Token = "0x4007AD2")]
    [FieldOffset(Offset = "0x50")]
    public string nickname;

    [Token(Token = "0x4007AD3")]
    [FieldOffset(Offset = "0x58")]
    public double utc_time;

    [Token(Token = "0x4007AD4")]
    [FieldOffset(Offset = "0x60")]
    public BackendUrls backend;

    [Token(Token = "0x4007AD5")]
    [FieldOffset(Offset = "0x68")]
    public long totalInGame;

    [Token(Token = "0x4007AD6")]
    [FieldOffset(Offset = "0x70")]
    public bool reportAvailable;

    [Token(Token = "0x4007AD7")]
    [FieldOffset(Offset = "0x78")]
    public Dictionary<EGame, bool> purchasedGames;

    [Token(Token = "0x4007AD8")]
    [FieldOffset(Offset = "0x80")]
    public bool isGameSynced;

    [Token(Token = "0x4007AD9")]
    [FieldOffset(Offset = "0x88")]
    public ELinkedPlatform[] linkedPlatforms;

    [Token(Token = "0x4007ADA")]
    [FieldOffset(Offset = "0x90")]
    public Dictionary<EGameMode, bool> availableGameModes;

    [Token(Token = "0x60082FC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LoginDataResponse()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060082FC token=0x60082FC RVA=0x6C2000");
    }
}
