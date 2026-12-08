// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A3C")]
public struct ObservedPlayerSpawnMessage
{
    [Token(Token = "0x400E906")]
    [FieldOffset(Offset = "0x0")]
    public byte[] ResourcesForLoad;

    [Token(Token = "0x400E907")]
    [FieldOffset(Offset = "0x8")]
    public byte[] CustomizationForLoad;

    [Token(Token = "0x400E908")]
    [FieldOffset(Offset = "0x10")]
    public float RemoteTime;

    [Token(Token = "0x400E909")]
    [FieldOffset(Offset = "0x14")]
    public Vector3 BodyPosition;

    [Token(Token = "0x400E90A")]
    [FieldOffset(Offset = "0x20")]
    public Dictionary<EBodyModelPart, MongoID> Customization;

    [Token(Token = "0x400E90B")]
    [FieldOffset(Offset = "0x28")]
    public EPlayerSide Side;

    [Token(Token = "0x400E90C")]
    [FieldOffset(Offset = "0x2C")]
    public WildSpawnType WildSpawnType;

    [Token(Token = "0x400E90D")]
    [FieldOffset(Offset = "0x30")]
    public string GroupID;

    [Token(Token = "0x400E90E")]
    [FieldOffset(Offset = "0x38")]
    public string TeamID;

    [Token(Token = "0x400E90F")]
    [FieldOffset(Offset = "0x40")]
    public bool IsAI;

    [Token(Token = "0x400E910")]
    [FieldOffset(Offset = "0x44")]
    public int RaidId;

    [Token(Token = "0x400E911")]
    [FieldOffset(Offset = "0x48")]
    public string ProfileID;

    [Token(Token = "0x400E912")]
    [FieldOffset(Offset = "0x50")]
    public Player.EVoipState VoIPState;

    [Token(Token = "0x400E913")]
    [FieldOffset(Offset = "0x58")]
    public string NickName;

    [Token(Token = "0x400E914")]
    [FieldOffset(Offset = "0x60")]
    public string AccountId;

    [Token(Token = "0x400E915")]
    [FieldOffset(Offset = "0x68")]
    public EArmorPlateCollider ArmorPlateColliderMask;

    [Token(Token = "0x400E916")]
    [FieldOffset(Offset = "0x6A")]
    public bool UseSimplifiedSkeleton;

    [Token(Token = "0x400E917")]
    [FieldOffset(Offset = "0x70")]
    public Inventory Inventory;

    [Token(Token = "0x400E918")]
    [FieldOffset(Offset = "0x78")]
    public SetHandsCommandMessage HandsController;

    [Token(Token = "0x400E919")]
    [FieldOffset(Offset = "0x80")]
    public MountingCommandMessage MountingMessage;

    [Token(Token = "0x400E91A")]
    [FieldOffset(Offset = "0x88")]
    public SkillsParamsCommandMessage SkillsParamsMessage;

    [Token(Token = "0x400E91B")]
    [FieldOffset(Offset = "0x90")]
    public PerksParamsCommandMessage PerksParamsMessage;

    [Token(Token = "0x400E91C")]
    [FieldOffset(Offset = "0x98")]
    public List<ObservedPlayerArmorInfo> ArmorsInfo;

    [Token(Token = "0x400E91D")]
    [FieldOffset(Offset = "0xA0")]
    public ArenaObservedPlayerSpawnMessage ArenaObservedPlayerSpawnMessage;

    [Token(Token = "0x400E91E")]
    [FieldOffset(Offset = "0xA8")]
    public List<DetailTraumaStageState> DetailTraumaStages;

    [Token(Token = "0x60107AC")]
    [Address(RVA = "0xF42720", Offset = "0xF41120", VA = "0x180F42720")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107AC token=0x60107AC RVA=0xF42720");
    }

    [Token(Token = "0x60107AD")]
    [Address(RVA = "0xF42C80", Offset = "0xF41680", VA = "0x180F42C80")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107AD token=0x60107AD RVA=0xF42C80");
    }

    [Token(Token = "0x60107AE")]
    [Address(RVA = "0xF43650", Offset = "0xF42050", VA = "0x180F43650")]
    private void SerializeDetailTraumaStages(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107AE token=0x60107AE RVA=0xF43650");
    }

    [Token(Token = "0x60107AF")]
    [Address(RVA = "0xF43820", Offset = "0xF42220", VA = "0x180F43820")]
    private void DeserializeDetailTraumaStages(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107AF token=0x60107AF RVA=0xF43820");
    }

    [Token(Token = "0x60107B0")]
    [Address(RVA = "0xF43AC0", Offset = "0xF424C0", VA = "0x180F43AC0")]
    public void SerializeCustomization(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107B0 token=0x60107B0 RVA=0xF43AC0");
    }

    [Token(Token = "0x60107B1")]
    [Address(RVA = "0xF43EF0", Offset = "0xF428F0", VA = "0x180F43EF0")]
    public void DeserializeCustomization(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107B1 token=0x60107B1 RVA=0xF43EF0");
    }

    [Token(Token = "0x60107B2")]
    [Address(RVA = "0xF44130", Offset = "0xF42B30", VA = "0x180F44130")]
    public void SerializeArmorsInfo(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107B2 token=0x60107B2 RVA=0xF44130");
    }

    [Token(Token = "0x60107B3")]
    [Address(RVA = "0xF44860", Offset = "0xF43260", VA = "0x180F44860")]
    public void DeserializeArmorsInfo(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060107B3 token=0x60107B3 RVA=0xF44860");
    }
}
