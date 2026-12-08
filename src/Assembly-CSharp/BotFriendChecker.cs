// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000584")]
public class BotFriendChecker : BotData
{
    [Token(Token = "0x4001E50")]
    private const float DIST_TO_AIM = 50f;

    [Token(Token = "0x4001E51")]
    private const float DIST_TO_LOOK = 50f;

    [Token(Token = "0x4001E52")]
    private const float DIST_TO_EAT = 50f;

    [Token(Token = "0x4001E53")]
    private const float DIST_TO_GESTUS = 20f;

    [Token(Token = "0x4001E54")]
    private const float DIST_TO_TILT = 50f;

    [Token(Token = "0x4001E55")]
    private const float DIST_TO_WATCH_WEAPON = 50f;

    [Token(Token = "0x4001E56")]
    [FieldOffset(Offset = "0x18")]
    private readonly float _distToBeClose;

    [Token(Token = "0x4001E57")]
    [FieldOffset(Offset = "0x20")]
    private readonly BotsConnections _botsConnections;

    [Token(Token = "0x4001E58")]
    [FieldOffset(Offset = "0x28")]
    private float _nextTimeCheck;

    [Token(Token = "0x4001E59")]
    [FieldOffset(Offset = "0x30")]
    private readonly WDictionary<EBotFriendAction> _chancesNoEat;

    [Token(Token = "0x4001E5A")]
    [FieldOffset(Offset = "0x38")]
    private readonly WDictionary<EBotFriendAction> _chancesTotal;

    [Token(Token = "0x6002918")]
    [Address(RVA = "0x1B19200", Offset = "0x1B17C00", VA = "0x181B19200")]
    public BotFriendChecker(BotOwner owner, BotsConnections botsConnections)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002918 token=0x6002918 RVA=0x1B19200");
    }

    [Token(Token = "0x6002919")]
    [Address(RVA = "0x1B196C0", Offset = "0x1B180C0", VA = "0x181B196C0")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002919 token=0x6002919 RVA=0x1B196C0");
    }
}
