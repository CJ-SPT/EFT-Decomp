// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000134")]
public class CoverPointMaster
{
    [Token(Token = "0x2000135")]
    public struct FriendCloseCoverData
    {
        [Token(Token = "0x4000736")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 CoverPos;

        [Token(Token = "0x4000737")]
        [FieldOffset(Offset = "0xC")]
        public float MinDistToFriend;
    }

    [Token(Token = "0x2000136")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x4000738")]
        [FieldOffset(Offset = "0x10")]
        public int recursionLevel;

        [Token(Token = "0x60007E5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007E5 token=0x60007E5 RVA=0x6C2000");
        }

        [Token(Token = "0x60007E6")]
        [Address(RVA = "0x1B5A810", Offset = "0x1B59210", VA = "0x181B5A810")]
        internal Tuple<float, float> _003CGetRadDebug_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007E6 token=0x60007E6 RVA=0x1B5A810");
        }
    }

    [Token(Token = "0x400072E")]
    public const float LOWEST_ANG_COVER = 0.1736482f;

    [Token(Token = "0x400072F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly NearCoverGroupsCache _nearCoverGroupsCache;

    [Token(Token = "0x4000730")]
    [FieldOffset(Offset = "0x10")]
    private CoverFindGraphSearchData _finderByGraph;

    [Token(Token = "0x4000731")]
    [FieldOffset(Offset = "0x18")]
    private bool canDraw;

    [Token(Token = "0x4000732")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<CustomNavigationPoint> _listToDel;

    [Token(Token = "0x4000733")]
    [FieldOffset(Offset = "0x28")]
    private HashSet<CustomNavigationPoint> _nearGroups;

    [Token(Token = "0x4000734")]
    [FieldOffset(Offset = "0x30")]
    private HashSet<CustomNavigationPoint> _nearGroupByPlace;

    [Token(Token = "0x4000735")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly BotZone BotZone__BackingField;

    [Token(Token = "0x1700021F")]
    public BotZone BotZone
    {
        [Token(Token = "0x60007D9")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060007D9 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BotZone__BackingField;
        }
    }

    [Token(Token = "0x60007D5")]
    [Address(RVA = "0x1B59140", Offset = "0x1B57B40", VA = "0x181B59140")]
    public static CoverPointMaster Create(BotZone zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007D5 token=0x60007D5 RVA=0x1B59140");
    }

    [Token(Token = "0x60007D6")]
    [Address(RVA = "0x1B591A0", Offset = "0x1B57BA0", VA = "0x181B591A0")]
    public static CustomNavigationPoint GetNearPoint(CustomNavigationPoint[] coverPointGroups, Vector3 playerPos, out float sDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007D6 token=0x60007D6 RVA=0x1B591A0");
    }

    [Token(Token = "0x60007D7")]
    [Address(RVA = "0x1B59260", Offset = "0x1B57C60", VA = "0x181B59260")]
    private static HashSet<CustomNavigationPoint> GetNearGroups(
        CustomNavigationPoint[] coverPointGroups,
        CoverSearchData data,
        int recursionLevel
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007D7 token=0x60007D7 RVA=0x1B59260");
    }

    [Token(Token = "0x60007D8")]
    [Address(RVA = "0x1B59300", Offset = "0x1B57D00", VA = "0x181B59300")]
    private static Func<Tuple<float, float>> GetRadDebug(int recursionLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007D8 token=0x60007D8 RVA=0x1B59300");
    }

    [Token(Token = "0x60007DA")]
    [Address(RVA = "0x1B593A0", Offset = "0x1B57DA0", VA = "0x181B593A0")]
    public CoverPointMaster(BotZone zone)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007DA token=0x60007DA RVA=0x1B593A0");
    }

    [Token(Token = "0x60007DB")]
    [Address(RVA = "0x1B596E0", Offset = "0x1B580E0", VA = "0x181B596E0")]
    public CustomNavigationPoint GetFreeClosePoint(Vector3 pos, BotCoversData bot, float minSDistToEnemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007DB token=0x60007DB RVA=0x1B596E0");
    }

    [Token(Token = "0x60007DC")]
    [Address(RVA = "0x1B59730", Offset = "0x1B58130", VA = "0x181B59730")]
    [CanBeNull]
    public CustomNavigationPoint GetCoverPointMain(CoverSearchData data, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007DC token=0x60007DC RVA=0x1B59730");
    }

    [Token(Token = "0x60007DD")]
    [Address(RVA = "0x1B59920", Offset = "0x1B58320", VA = "0x181B59920")]
    public bool IsCurrentPointGood(CoverSearchType searchType, CoverSearchData data, out CustomNavigationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007DD token=0x60007DD RVA=0x1B59920");
    }

    [Token(Token = "0x60007DE")]
    [Address(RVA = "0x1B59E90", Offset = "0x1B58890", VA = "0x181B59E90")]
    public List<CustomNavigationPoint> GetClosePoints(Vector3 pos, BotOwner bot, float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007DE token=0x60007DE RVA=0x1B59E90");
    }

    [Token(Token = "0x60007DF")]
    [Address(RVA = "0x1B59EE0", Offset = "0x1B588E0", VA = "0x181B59EE0")]
    [CanBeNull]
    public CustomNavigationPoint ClosestGreenPoint(
        Vector3 point,
        BotOwner bot,
        FriendCloseCoverData? friendCover,
        int? placeId,
        out float sDist
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007DF token=0x60007DF RVA=0x1B59EE0");
    }

    [Token(Token = "0x60007E0")]
    [Address(RVA = "0x1B59F80", Offset = "0x1B58980", VA = "0x181B59F80")]
    [CanBeNull]
    public CustomNavigationPoint ClosestGreenPoint(
        Vector3 point,
        BotOwner bot,
        FriendCloseCoverData? friendCover,
        int? placeId,
        CoverLevel minCoverLevel,
        out float sDist
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007E0 token=0x60007E0 RVA=0x1B59F80");
    }

    [Token(Token = "0x60007E1")]
    [Address(RVA = "0x1B5A020", Offset = "0x1B58A20", VA = "0x181B5A020")]
    [CanBeNull]
    public CustomNavigationPoint ClosestGreenPoint(
        Vector3 point,
        BotOwner bot,
        float minDistToTarget,
        Vector3 trg,
        FriendCloseCoverData? friendCover,
        out float sDist
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007E1 token=0x60007E1 RVA=0x1B5A020");
    }

    [Token(Token = "0x60007E2")]
    [Address(RVA = "0x1B5A140", Offset = "0x1B58B40", VA = "0x181B5A140")]
    [CanBeNull]
    private CustomNavigationPoint GetCoverPointMain2(CoverSearchData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007E2 token=0x60007E2 RVA=0x1B5A140");
    }

    [Token(Token = "0x60007E3")]
    [Address(RVA = "0x1B5A5A0", Offset = "0x1B58FA0", VA = "0x181B5A5A0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007E3 token=0x60007E3 RVA=0x1B5A5A0");
    }

    [Token(Token = "0x60007E4")]
    [Address(RVA = "0x1B5A750", Offset = "0x1B59150", VA = "0x181B5A750")]
    static CoverPointMaster()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007E4 token=0x60007E4 RVA=0x1B5A750");
    }
}
