// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x20005B3")]
public class BotGroupDangerAreas
{
    [Token(Token = "0x4001F18")]
    private const float S_RAD_TO_START_ATTACK = 3600f;

    [Token(Token = "0x4001F19")]
    [FieldOffset(Offset = "0x10")]
    private float _nextCheckPeriod;

    [Token(Token = "0x4001F1A")]
    [FieldOffset(Offset = "0x18")]
    private readonly BotZoneDangerAreas _datas;

    [Token(Token = "0x4001F1B")]
    [FieldOffset(Offset = "0x20")]
    private readonly BotsGroup _group;

    [Token(Token = "0x4001F1C")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<MiniAssaultBotsGroup> _assaultGroups;

    [Token(Token = "0x4001F1D")]
    [FieldOffset(Offset = "0x30")]
    private readonly bool _canUse;

    [Token(Token = "0x17000694")]
    public int DangerZonesCount
    {
        [Token(Token = "0x6002A6A")]
        [Address(RVA = "0x1B321F0", Offset = "0x1B30BF0", VA = "0x181B321F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A6A token=0x6002A6A RVA=0x1B321F0"); }
    }

    [Token(Token = "0x17000695")]
    public int AssaultGroupsCount
    {
        [Token(Token = "0x6002A6B")]
        [Address(RVA = "0x1B32240", Offset = "0x1B30C40", VA = "0x181B32240")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A6B token=0x6002A6B RVA=0x1B32240"); }
    }

    [Token(Token = "0x6002A6C")]
    [Address(RVA = "0x1B32290", Offset = "0x1B30C90", VA = "0x181B32290")]
    public BotGroupDangerAreas(BotZoneDangerAreas botZoneDangerAreas, BotsGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A6C token=0x6002A6C RVA=0x1B32290");
    }

    [Token(Token = "0x6002A6D")]
    [Address(RVA = "0x1B32460", Offset = "0x1B30E60", VA = "0x181B32460")]
    public void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A6D token=0x6002A6D RVA=0x1B32460");
    }

    [Token(Token = "0x6002A6E")]
    [Address(RVA = "0x1B32690", Offset = "0x1B31090", VA = "0x181B32690")]
    private void CheckBotsForArea(AIDangerArea botZoneDangerArea)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A6E token=0x6002A6E RVA=0x1B32690");
    }

    [Token(Token = "0x6002A6F")]
    [Address(RVA = "0x1B32B70", Offset = "0x1B31570", VA = "0x181B32B70")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002A6F token=0x6002A6F RVA=0x1B32B70");
    }
}
