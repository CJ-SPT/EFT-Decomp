// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200095C")]
public static class WildSpawnTypeExtension
{
    [Token(Token = "0x4003735")]
    private const string SCAV_ROLE_BOSS = "ScavRole/Boss";

    [Token(Token = "0x4003736")]
    private const string SCAV_ROLE_FOLLOWER = "ScavRole/Follower";

    [Token(Token = "0x4003737")]
    private const string SCAV_ROLE_SECTANT = "ScavRole/Sectant";

    [Token(Token = "0x4003738")]
    private const string SCAV_ROLE_CIVILIAN = "ScavRole/Civilian";

    [Token(Token = "0x4003739")]
    [FieldOffset(Offset = "0x0")]
    private static bool _isInited;

    [Token(Token = "0x400373A")]
    [FieldOffset(Offset = "0x8")]
    private static Dictionary<WildSpawnType, WildSpawnTypeSettings> _spawnTypeSettings;

    [Token(Token = "0x400373B")]
    [FieldOffset(Offset = "0x10")]
    private static readonly Dictionary<WildSpawnType, HashSet<WildSpawnType>> ComparableCache;

    [Token(Token = "0x400373C")]
    [FieldOffset(Offset = "0x18")]
    private static readonly List<WildSpawnType> comparableTypesKolontay;

    [Token(Token = "0x400373D")]
    [FieldOffset(Offset = "0x20")]
    private static readonly List<WildSpawnType> comparableTypesBoar;

    [Token(Token = "0x400373E")]
    [FieldOffset(Offset = "0x28")]
    private static readonly List<WildSpawnType> comparableTypesGluhar;

    [Token(Token = "0x400373F")]
    [FieldOffset(Offset = "0x30")]
    private static readonly List<WildSpawnType> comparableTypesBullyBD;

    [Token(Token = "0x4003740")]
    [FieldOffset(Offset = "0x38")]
    private static readonly List<WildSpawnType> comparableTypesBully;

    [Token(Token = "0x4003741")]
    [FieldOffset(Offset = "0x40")]
    private static readonly List<WildSpawnType> comparableTypesZryachiy;

    [Token(Token = "0x4003742")]
    [FieldOffset(Offset = "0x48")]
    private static readonly List<WildSpawnType> comparableTypesKojaniy;

    [Token(Token = "0x4003743")]
    [FieldOffset(Offset = "0x50")]
    private static readonly List<WildSpawnType> comparableTypesKnight;

    [Token(Token = "0x4003744")]
    [FieldOffset(Offset = "0x58")]
    private static readonly List<WildSpawnType> comparableTypesWedgeLab;

    [Token(Token = "0x4003745")]
    [FieldOffset(Offset = "0x60")]
    private static readonly List<WildSpawnType> comparableTypesScourgeEventLab;

    [Token(Token = "0x4003746")]
    [FieldOffset(Offset = "0x68")]
    private static readonly List<WildSpawnType> comparableTypesInfected;

    [Token(Token = "0x4003747")]
    [FieldOffset(Offset = "0x70")]
    private static readonly List<WildSpawnType> comparableTypesSanitar;

    [Token(Token = "0x4003748")]
    [FieldOffset(Offset = "0x78")]
    private static readonly List<WildSpawnType> comparableTypesSectants;

    [Token(Token = "0x4003749")]
    [FieldOffset(Offset = "0x80")]
    private static readonly List<WildSpawnType> comparableTypesEventSectants;

    [Token(Token = "0x400374A")]
    [FieldOffset(Offset = "0x88")]
    private static readonly List<WildSpawnType> comparableTypesEventSentry;

    [Token(Token = "0x400374B")]
    [FieldOffset(Offset = "0x90")]
    private static readonly List<WildSpawnType> comparableTypesTest;

    [Token(Token = "0x17000AEA")]
    private static string SCAV_ROLE_DEFAULT
    {
        [Token(Token = "0x60043E6")]
        [Address(RVA = "0x1D75360", Offset = "0x1D73D60", VA = "0x181D75360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043E6 token=0x60043E6 RVA=0x1D75360"); }
    }

    [Token(Token = "0x60043E7")]
    [Address(RVA = "0x1D753D0", Offset = "0x1D73DD0", VA = "0x181D753D0")]
    public static string GetScavRoleKey(this WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043E7 token=0x60043E7 RVA=0x1D753D0");
    }

    [Token(Token = "0x60043E8")]
    [Address(RVA = "0x1D75460", Offset = "0x1D73E60", VA = "0x181D75460")]
    public static bool IsHostileToEverybody(this WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043E8 token=0x60043E8 RVA=0x1D75460");
    }

    [Token(Token = "0x60043E9")]
    [Address(RVA = "0x1D754F0", Offset = "0x1D73EF0", VA = "0x181D754F0")]
    public static bool IsMidPriorityBossOrFollower(this WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043E9 token=0x60043E9 RVA=0x1D754F0");
    }

    [Token(Token = "0x60043EA")]
    [Address(RVA = "0x1D75510", Offset = "0x1D73F10", VA = "0x181D75510")]
    public static bool ShallUseFastAnimator(this WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043EA token=0x60043EA RVA=0x1D75510");
    }

    [Token(Token = "0x60043EB")]
    [Address(RVA = "0x1D75530", Offset = "0x1D73F30", VA = "0x181D75530")]
    public static void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043EB token=0x60043EB RVA=0x1D75530");
    }

    [Token(Token = "0x60043EC")]
    [Address(RVA = "0x1D75BE0", Offset = "0x1D745E0", VA = "0x181D75BE0")]
    public static bool CountAsBossForStatistics(this WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043EC token=0x60043EC RVA=0x1D75BE0");
    }

    [Token(Token = "0x60043ED")]
    [Address(RVA = "0x1D75CC0", Offset = "0x1D746C0", VA = "0x181D75CC0")]
    public static bool IsSuitable(WildSpawnType test1, WildSpawnType test2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043ED token=0x60043ED RVA=0x1D75CC0");
    }

    [Token(Token = "0x60043EE")]
    [Address(RVA = "0x1D75DB0", Offset = "0x1D747B0", VA = "0x181D75DB0")]
    public static ETagStatus GetPhraseTagFromRole(WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043EE token=0x60043EE RVA=0x1D75DB0");
    }

    [Token(Token = "0x60043EF")]
    [Address(RVA = "0x1D75E60", Offset = "0x1D74860", VA = "0x181D75E60")]
    private static void SubInitList(List<WildSpawnType> p0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043EF token=0x60043EF RVA=0x1D75E60");
    }

    [Token(Token = "0x60043F0")]
    [Address(RVA = "0x1D76290", Offset = "0x1D74C90", VA = "0x181D76290")]
    public static bool IsBoss(this WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043F0 token=0x60043F0 RVA=0x1D76290");
    }

    [Token(Token = "0x60043F1")]
    [Address(RVA = "0x1D76340", Offset = "0x1D74D40", VA = "0x181D76340")]
    public static bool IsPureBoss(this WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043F1 token=0x60043F1 RVA=0x1D76340");
    }

    [Token(Token = "0x60043F2")]
    [Address(RVA = "0x1D76450", Offset = "0x1D74E50", VA = "0x181D76450")]
    public static bool IsExUsec(this WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043F2 token=0x60043F2 RVA=0x1D76450");
    }

    [Token(Token = "0x60043F3")]
    [Address(RVA = "0x1D76470", Offset = "0x1D74E70", VA = "0x181D76470")]
    public static bool IsExUsecForKeeperService(this WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043F3 token=0x60043F3 RVA=0x1D76470");
    }

    [Token(Token = "0x60043F4")]
    [Address(RVA = "0x1D764E0", Offset = "0x1D74EE0", VA = "0x181D764E0")]
    public static bool IsVSRF(this WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043F4 token=0x60043F4 RVA=0x1D764E0");
    }

    [Token(Token = "0x60043F5")]
    [Address(RVA = "0x1D76500", Offset = "0x1D74F00", VA = "0x181D76500")]
    public static bool IsSectant(this WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043F5 token=0x60043F5 RVA=0x1D76500");
    }

    [Token(Token = "0x60043F6")]
    [Address(RVA = "0x1D76520", Offset = "0x1D74F20", VA = "0x181D76520")]
    public static bool IsPmcBot(this WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043F6 token=0x60043F6 RVA=0x1D76520");
    }

    [Token(Token = "0x60043F7")]
    [Address(RVA = "0x1D76530", Offset = "0x1D74F30", VA = "0x181D76530")]
    public static bool IsInfected(this WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043F7 token=0x60043F7 RVA=0x1D76530");
    }

    [Token(Token = "0x60043F8")]
    [Address(RVA = "0x1D76550", Offset = "0x1D74F50", VA = "0x181D76550")]
    public static bool IsFollower(this WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043F8 token=0x60043F8 RVA=0x1D76550");
    }

    [Token(Token = "0x60043F9")]
    [Address(RVA = "0x1D765E0", Offset = "0x1D74FE0", VA = "0x181D765E0")]
    public static bool IsBossOrFollower(this WildSpawnType role)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043F9 token=0x60043F9 RVA=0x1D765E0");
    }

    [Token(Token = "0x60043FA")]
    [Address(RVA = "0x1D76660", Offset = "0x1D75060", VA = "0x181D76660")]
    static WildSpawnTypeExtension()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060043FA token=0x60043FA RVA=0x1D76660");
    }
}
