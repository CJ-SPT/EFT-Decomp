// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NetworkPackets;

[Token(Token = "0x200000A")]
public struct DeathPacket
{
    [Token(Token = "0x4000026")]
    [FieldOffset(Offset = "0x0")]
    public static readonly DeathPacket ALIVE_PACKET;

    [Token(Token = "0x4000027")]
    public const string KILLED_STATUS = "Killed by";

    [Token(Token = "0x4000028")]
    public const string DIED_STATUS = "Died";

    [Token(Token = "0x4000029")]
    [FieldOffset(Offset = "0x0")]
    public bool IsAlive;

    [Token(Token = "0x400002A")]
    [FieldOffset(Offset = "0x4")]
    public int InventoryHashSum;

    [Token(Token = "0x400002B")]
    [FieldOffset(Offset = "0x8")]
    public double Time;

    [Token(Token = "0x400002C")]
    [FieldOffset(Offset = "0x10")]
    public string AccountId;

    [Token(Token = "0x400002D")]
    [FieldOffset(Offset = "0x18")]
    public string ProfileId;

    [Token(Token = "0x400002E")]
    [FieldOffset(Offset = "0x20")]
    public string Nickname;

    [Token(Token = "0x400002F")]
    [FieldOffset(Offset = "0x28")]
    public int Side;

    [Token(Token = "0x4000030")]
    [FieldOffset(Offset = "0x30")]
    public string Status;

    [Token(Token = "0x4000031")]
    [FieldOffset(Offset = "0x38")]
    public string KillerAccountId;

    [Token(Token = "0x4000032")]
    [FieldOffset(Offset = "0x40")]
    public string KillerProfileId;

    [Token(Token = "0x4000033")]
    [FieldOffset(Offset = "0x48")]
    public string KillerName;

    [Token(Token = "0x4000034")]
    [FieldOffset(Offset = "0x50")]
    public int Level;

    [Token(Token = "0x4000035")]
    [FieldOffset(Offset = "0x58")]
    public string WeaponName;

    [Token(Token = "0x4000036")]
    [FieldOffset(Offset = "0x60")]
    public CorpseImpulse CorpseImpulse;

    [Token(Token = "0x4000037")]
    [FieldOffset(Offset = "0x8C")]
    public int Role;

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x486DF50", Offset = "0x486C950", VA = "0x18486DF50")]
    public DeathPacket(
        int inventoryHashSum,
        double time,
        string accountId,
        string profileId,
        string nickname,
        int side,
        string status,
        string killerAccountId,
        string killerProfileId,
        string killerName,
        int level,
        string weaponName,
        int role
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x486DF50");
    }

    [Token(Token = "0x600000A")]
    [Address(RVA = "0x486E260", Offset = "0x486CC60", VA = "0x18486E260", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x486E260");
    }

    [Token(Token = "0x600000B")]
    [Address(RVA = "0x486EC50", Offset = "0x486D650", VA = "0x18486EC50")]
    static DeathPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x486EC50");
    }
}
