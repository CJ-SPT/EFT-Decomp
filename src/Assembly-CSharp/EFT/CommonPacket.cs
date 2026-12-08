// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using EFT.NetworkPackets;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001CAA")]
public sealed class CommonPacket
{
    [Token(Token = "0x400A774")]
    [FieldOffset(Offset = "0x10")]
    public SyncPositionPacket? SyncPositionPacket;

    [Token(Token = "0x400A775")]
    [FieldOffset(Offset = "0x28")]
    public SwitchRenderersPacket? SwitchRenderersPacket;

    [Token(Token = "0x400A776")]
    [FieldOffset(Offset = "0x30")]
    public ChangeSkillExperiencePacket? ChangeSkillLevelPacket;

    [Token(Token = "0x400A777")]
    [FieldOffset(Offset = "0x50")]
    public ChangeMasteringExperiencePacket? ChangeMasteringLevelPacket;

    [Token(Token = "0x600BD98")]
    [Address(RVA = "0x911B90", Offset = "0x910590", VA = "0x180911B90", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD98 token=0x600BD98 RVA=0x911B90");
    }

    [Token(Token = "0x600BD99")]
    [Address(RVA = "0x911E60", Offset = "0x910860", VA = "0x180911E60")]
    public static CommonPacket Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD99 token=0x600BD99 RVA=0x911E60");
    }

    [Token(Token = "0x600BD9A")]
    [Address(RVA = "0x912140", Offset = "0x910B40", VA = "0x180912140")]
    public void AddChangeSkillLevelPacket(byte skillId, float value, float effectiveness, float pointsEarned)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD9A token=0x600BD9A RVA=0x912140");
    }

    [Token(Token = "0x600BD9B")]
    [Address(RVA = "0x912200", Offset = "0x910C00", VA = "0x180912200")]
    public void AddChangeMasteringLevelPacket(string groupName, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD9B token=0x600BD9B RVA=0x912200");
    }

    [Token(Token = "0x600BD9C")]
    [Address(RVA = "0x9122E0", Offset = "0x910CE0", VA = "0x1809122E0")]
    public void AddSyncPositionPacket(byte iteration, Vector3 position, SyncPositionReason reason)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD9C token=0x600BD9C RVA=0x9122E0");
    }

    [Token(Token = "0x600BD9D")]
    [Address(RVA = "0x9123B0", Offset = "0x910DB0", VA = "0x1809123B0")]
    public void AddSwitchRenderersPacket(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD9D token=0x600BD9D RVA=0x9123B0");
    }

    [Token(Token = "0x600BD9E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CommonPacket()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BD9E token=0x600BD9E RVA=0x6C2000");
    }
}
