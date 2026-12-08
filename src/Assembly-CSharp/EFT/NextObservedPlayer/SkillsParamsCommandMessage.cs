// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029E9")]
public sealed class SkillsParamsCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7D3")]
    [FieldOffset(Offset = "0x10")]
    public float CovertMovementSpeed;

    [Token(Token = "0x400E7D4")]
    [FieldOffset(Offset = "0x14")]
    public float CovertMovementHardSurfaceReduction;

    [Token(Token = "0x400E7D5")]
    [FieldOffset(Offset = "0x18")]
    public float CovertMovementSoftSurfaceReduction;

    [Token(Token = "0x400E7D6")]
    [FieldOffset(Offset = "0x1C")]
    public float CovertMovementEquipment;

    [Token(Token = "0x400E7D7")]
    [FieldOffset(Offset = "0x20")]
    public float BotSoundCoef;

    [Token(Token = "0x400E7D8")]
    [FieldOffset(Offset = "0x24")]
    public bool HeavyVestNoBodyDamageDeflectChance;

    [Token(Token = "0x400E7D9")]
    [FieldOffset(Offset = "0x28")]
    public float WeaponDurabilityLosOnShotReduce;

    [Token(Token = "0x400E7DA")]
    [FieldOffset(Offset = "0x2C")]
    public float AimingVolumeReduction;

    [Token(Token = "0x170027A6")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010583")]
        [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010583 token=0x6010583 RVA=0x90B070"); }
    }

    [Token(Token = "0x6010582")]
    [Address(RVA = "0xF13E50", Offset = "0xF12850", VA = "0x180F13E50")]
    public static SkillsParamsCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010582 token=0x6010582 RVA=0xF13E50");
    }

    [Token(Token = "0x6010584")]
    [Address(RVA = "0xF13E90", Offset = "0xF12890", VA = "0x180F13E90", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010584 token=0x6010584 RVA=0xF13E90");
    }

    [Token(Token = "0x6010585")]
    [Address(RVA = "0xF14190", Offset = "0xF12B90", VA = "0x180F14190", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010585 token=0x6010585 RVA=0xF14190");
    }

    [Token(Token = "0x6010586")]
    [Address(RVA = "0xF14370", Offset = "0xF12D70", VA = "0x180F14370", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010586 token=0x6010586 RVA=0xF14370");
    }

    [Token(Token = "0x6010587")]
    [Address(RVA = "0xF14400", Offset = "0xF12E00", VA = "0x180F14400", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010587 token=0x6010587 RVA=0xF14400");
    }

    [Token(Token = "0x6010588")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SkillsParamsCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010588 token=0x6010588 RVA=0x6C2000");
    }
}
