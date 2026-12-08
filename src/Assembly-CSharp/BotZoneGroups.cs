// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x20005BA")]
public class BotZoneGroups
{
    [Token(Token = "0x4001F2A")]
    [FieldOffset(Offset = "0x10")]
    private readonly List<BotsGroup> _noConnectionGroups;

    [Token(Token = "0x4001F2B")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<WildSpawnType, BotsGroup> data;

    [Token(Token = "0x4001F2C")]
    [FieldOffset(Offset = "0x20")]
    private readonly EPlayerSide[] sides;

    [Token(Token = "0x4001F2D")]
    [FieldOffset(Offset = "0x28")]
    private readonly HashSet<BotsGroup> _bossGroup;

    [Token(Token = "0x4001F2E")]
    [FieldOffset(Offset = "0x0")]
    private static WildSpawnType[] roles;

    [Token(Token = "0x6002A98")]
    [Address(RVA = "0x1B37150", Offset = "0x1B35B50", VA = "0x181B37150")]
    public BotZoneGroups()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A98 token=0x6002A98 RVA=0x1B37150");
    }

    [Token(Token = "0x6002A99")]
    [Address(RVA = "0x1B37400", Offset = "0x1B35E00", VA = "0x181B37400")]
    [CanBeNull]
    public BotsGroup Group(bool isBossOrFollower, WildSpawnType spawnType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A99 token=0x6002A99 RVA=0x1B37400");
    }

    [Token(Token = "0x6002A9A")]
    [Address(RVA = "0x1B378F0", Offset = "0x1B362F0", VA = "0x181B378F0")]
    [CanBeNull]
    public List<BotsGroup> GetAllGroupsDebug()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A9A token=0x6002A9A RVA=0x1B378F0");
    }

    [Token(Token = "0x6002A9B")]
    [Address(RVA = "0x1B37CF0", Offset = "0x1B366F0", VA = "0x181B37CF0")]
    public HashSet<BotsGroup> GetGroups(bool notNull)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A9B token=0x6002A9B RVA=0x1B37CF0");
    }

    [Token(Token = "0x6002A9C")]
    [Address(RVA = "0x1B37FE0", Offset = "0x1B369E0", VA = "0x181B37FE0")]
    public void Set(EPlayerSide side, BotsGroup gr, bool bossOrFollower)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A9C token=0x6002A9C RVA=0x1B37FE0");
    }

    [Token(Token = "0x6002A9D")]
    [Address(RVA = "0x1B38150", Offset = "0x1B36B50", VA = "0x181B38150")]
    public List<string> MessageInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A9D token=0x6002A9D RVA=0x1B38150");
    }

    [Token(Token = "0x6002A9E")]
    [Address(RVA = "0x1B383A0", Offset = "0x1B36DA0", VA = "0x181B383A0")]
    public string MessageInfoWide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A9E token=0x6002A9E RVA=0x1B383A0");
    }

    [Token(Token = "0x6002A9F")]
    [Address(RVA = "0x1B38600", Offset = "0x1B37000", VA = "0x181B38600")]
    public void AddNoKey(BotsGroup gr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A9F token=0x6002A9F RVA=0x1B38600");
    }

    [Token(Token = "0x6002AA0")]
    [Address(RVA = "0x1B38660", Offset = "0x1B37060", VA = "0x181B38660")]
    public void AddBot(BotOwner bot, bool freeForAll)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AA0 token=0x6002AA0 RVA=0x1B38660");
    }

    [Token(Token = "0x6002AA1")]
    [Address(RVA = "0x1B38860", Offset = "0x1B37260", VA = "0x181B38860")]
    private bool IsSuitable(BotsGroup group, WildSpawnType spawnType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AA1 token=0x6002AA1 RVA=0x1B38860");
    }

    [Token(Token = "0x6002AA2")]
    [Address(RVA = "0x1B38910", Offset = "0x1B37310", VA = "0x181B38910")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AA2 token=0x6002AA2 RVA=0x1B38910");
    }

    [Token(Token = "0x6002AA3")]
    [Address(RVA = "0x1B38E00", Offset = "0x1B37800", VA = "0x181B38E00")]
    static BotZoneGroups()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002AA3 token=0x6002AA3 RVA=0x1B38E00");
    }
}
