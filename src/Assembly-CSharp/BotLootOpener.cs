// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Interactive;
using Il2CppDummyDll;

[Token(Token = "0x2000346")]
public class BotLootOpener : BotData
{
    [Token(Token = "0x4001117")]
    public const float DIR_SIDE_MAX_SQRT = 4f;

    [Token(Token = "0x4001118")]
    private const float CHECK_RUN_DIST = 27.039997f;

    [Token(Token = "0x4001119")]
    private const float MAX_DIST = 49f;

    [Token(Token = "0x400111A")]
    private const float OPEN_DIST = 16f;

    [Token(Token = "0x400111B")]
    [FieldOffset(Offset = "0x18")]
    private LootableContainer _curLoot;

    [Token(Token = "0x400111C")]
    [FieldOffset(Offset = "0x20")]
    private float _nextPosibleDoorOpenTime;

    [Token(Token = "0x400111D")]
    [FieldOffset(Offset = "0x24")]
    private float _traversingEnd;

    [Token(Token = "0x400111E")]
    [FieldOffset(Offset = "0x28")]
    private float _deltaTime;

    [Token(Token = "0x400111F")]
    [FieldOffset(Offset = "0x2C")]
    private float _searchCloseDoorTime;

    [Token(Token = "0x4001120")]
    [FieldOffset(Offset = "0x30")]
    private bool _traversingLink;

    [Token(Token = "0x6001563")]
    [Address(RVA = "0xA640F0", Offset = "0xA62AF0", VA = "0x180A640F0")]
    public BotLootOpener(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001563 token=0x6001563 RVA=0xA640F0");
    }

    [Token(Token = "0x6001564")]
    [Address(RVA = "0xA641B0", Offset = "0xA62BB0", VA = "0x180A641B0")]
    public void Interact(LootableContainer door, EInteractionType Etype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001564 token=0x6001564 RVA=0xA641B0");
    }
}
