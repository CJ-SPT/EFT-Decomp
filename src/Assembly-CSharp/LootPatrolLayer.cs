// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200042A")]
public class LootPatrolLayer : BaseLogicLayer
{
    [Serializable]
    [Token(Token = "0x200042B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400157F")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4001580")]
        [FieldOffset(Offset = "0x8")]
        public static Func<GroupPoint, bool> _003C_003E9__30_0;

        [Token(Token = "0x4001581")]
        [FieldOffset(Offset = "0x10")]
        public static Func<GroupPoint, bool> _003C_003E9__30_1;

        [Token(Token = "0x6001DF2")]
        [Address(RVA = "0x1577770", Offset = "0x1576170", VA = "0x181577770")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DF2 token=0x6001DF2 RVA=0x1577770");
        }

        [Token(Token = "0x6001DF3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DF3 token=0x6001DF3 RVA=0x6C2000");
        }

        [Token(Token = "0x6001DF4")]
        [Address(RVA = "0x13E0C60", Offset = "0x13DF660", VA = "0x1813E0C60")]
        internal bool _003CFindPointFromFullMapPatrolLayer_003Eb__30_0(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DF4 token=0x6001DF4 RVA=0x13E0C60");
        }

        [Token(Token = "0x6001DF5")]
        [Address(RVA = "0x13E0C60", Offset = "0x13DF660", VA = "0x1813E0C60")]
        internal bool _003CFindPointFromFullMapPatrolLayer_003Eb__30_1(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DF5 token=0x6001DF5 RVA=0x13E0C60");
        }
    }

    [Token(Token = "0x400156D")]
    private const int LARGE_GROUP_SEPARATION_LIMIT = 5;

    [Token(Token = "0x400156E")]
    private const float LOOTING_TIME = 120f;

    [Token(Token = "0x400156F")]
    [FieldOffset(Offset = "0x90")]
    private bool haveUnlootedClustersCache;

    [Token(Token = "0x4001570")]
    [FieldOffset(Offset = "0x91")]
    private bool _clusterReached;

    [Token(Token = "0x4001571")]
    [FieldOffset(Offset = "0x94")]
    private float _recalcCacheTime;

    [Token(Token = "0x4001572")]
    [FieldOffset(Offset = "0x98")]
    private bool _waitGroup;

    [Token(Token = "0x4001573")]
    [FieldOffset(Offset = "0x99")]
    private bool _holdNoLoot;

    [Token(Token = "0x4001574")]
    [FieldOffset(Offset = "0x9A")]
    private bool _waitLeader;

    [Token(Token = "0x4001575")]
    [FieldOffset(Offset = "0x9B")]
    private bool _gotoLootCluster;

    [Token(Token = "0x4001576")]
    [FieldOffset(Offset = "0x9C")]
    private float _lastDistanceToTarget;

    [Token(Token = "0x4001577")]
    [FieldOffset(Offset = "0xA0")]
    private float _lastDistanceToTargetUpdateTime;

    [Token(Token = "0x4001578")]
    [FieldOffset(Offset = "0xA4")]
    private bool _stuckedInTacticalMove;

    [Token(Token = "0x4001579")]
    [FieldOffset(Offset = "0xA8")]
    private float _lastLootPatrolDecisionTime;

    [Token(Token = "0x400157A")]
    [FieldOffset(Offset = "0xAC")]
    private int _emptyClusterSwitchCount;

    [Token(Token = "0x400157B")]
    [FieldOffset(Offset = "0xB0")]
    private CustomNavigationPoint _targetCoverPointToMoveTactical;

    [Token(Token = "0x400157C")]
    [FieldOffset(Offset = "0xB8")]
    private CustomNavigationPoint _point;

    [Token(Token = "0x400157D")]
    [FieldOffset(Offset = "0xC0")]
    private AICorePoint _lastCore;

    [Token(Token = "0x400157E")]
    [FieldOffset(Offset = "0xC8")]
    private float _lastTimeSetPoint;

    [Token(Token = "0x17000568")]
    private AILootPointsCluster TargetLootCluster
    {
        [Token(Token = "0x6001DD8")]
        [Address(RVA = "0x1571EA0", Offset = "0x15708A0", VA = "0x181571EA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DD8 token=0x6001DD8 RVA=0x1571EA0"); }
    }

    [Token(Token = "0x6001DD9")]
    [Address(RVA = "0xF28980", Offset = "0xF27380", VA = "0x180F28980")]
    public LootPatrolLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DD9 token=0x6001DD9 RVA=0xF28980");
    }

    [Token(Token = "0x6001DDA")]
    [Address(RVA = "0x1571EE0", Offset = "0x15708E0", VA = "0x181571EE0")]
    private bool LootingTimeExpired()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DDA token=0x6001DDA RVA=0x1571EE0");
    }

    [Token(Token = "0x6001DDB")]
    [Address(RVA = "0x1571FD0", Offset = "0x15709D0", VA = "0x181571FD0")]
    public IBotOwner GetLeader(IBotOwner target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DDB token=0x6001DDB RVA=0x1571FD0");
    }

    [Token(Token = "0x6001DDC")]
    [Address(RVA = "0x15721D0", Offset = "0x1570BD0", VA = "0x1815721D0")]
    public IBotOwner GetLeader()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DDC token=0x6001DDC RVA=0x15721D0");
    }

    [Token(Token = "0x6001DDD")]
    [Address(RVA = "0x15721E0", Offset = "0x1570BE0", VA = "0x1815721E0")]
    public bool IAmLeader()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DDD token=0x6001DDD RVA=0x15721E0");
    }

    [Token(Token = "0x6001DDE")]
    [Address(RVA = "0x1572230", Offset = "0x1570C30", VA = "0x181572230", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DDE token=0x6001DDE RVA=0x1572230");
    }

    [Token(Token = "0x6001DDF")]
    [Address(RVA = "0x1573AA0", Offset = "0x15724A0", VA = "0x181573AA0")]
    private bool TrySelectLootCluster(out AICoreActionResult<BotLogicDecision, CoreActionResultParams> earlyDecision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DDF token=0x6001DDF RVA=0x1573AA0");
    }

    [Token(Token = "0x6001DE0")]
    [Address(RVA = "0x1574260", Offset = "0x1572C60", VA = "0x181574260")]
    private bool GroupStillLootsCluster(AILootPointsCluster cluster)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DE0 token=0x6001DE0 RVA=0x1574260");
    }

    [Token(Token = "0x6001DE1")]
    [Address(RVA = "0x1574370", Offset = "0x1572D70", VA = "0x181574370")]
    private void SyncTargetLootClusterWithLeader()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DE1 token=0x6001DE1 RVA=0x1574370");
    }

    [Token(Token = "0x6001DE2")]
    [Address(RVA = "0x1574860", Offset = "0x1573260", VA = "0x181574860", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DE2 token=0x6001DE2 RVA=0x1574860");
    }

    [Token(Token = "0x6001DE3")]
    [Address(RVA = "0x1574EA0", Offset = "0x15738A0", VA = "0x181574EA0")]
    public CustomNavigationPoint FindPointFromFullMapPatrolLayer(
        CoverSearchData data,
        Func<CoverSearchData, CustomNavigationPoint> p,
        bool checkCurrent
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DE3 token=0x6001DE3 RVA=0x1574EA0");
    }

    [Token(Token = "0x6001DE4")]
    [Address(RVA = "0x1575870", Offset = "0x1574270", VA = "0x181575870")]
    private bool CheckCanLootCluster(AILootPointsCluster cluster)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DE4 token=0x6001DE4 RVA=0x1575870");
    }

    [Token(Token = "0x6001DE5")]
    [Address(RVA = "0x15758E0", Offset = "0x15742E0", VA = "0x1815758E0")]
    private AILootPointsCluster GetNearestLootCluster(IBotOwner leader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DE5 token=0x6001DE5 RVA=0x15758E0");
    }

    [Token(Token = "0x6001DE6")]
    [Address(RVA = "0x1575B60", Offset = "0x1574560", VA = "0x181575B60")]
    private List<AILootPointsCluster> GetNearestLootClusters(IBotOwner leader, int amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DE6 token=0x6001DE6 RVA=0x1575B60");
    }

    [Token(Token = "0x6001DE7")]
    [Address(RVA = "0x1576170", Offset = "0x1574B70", VA = "0x181576170")]
    private bool IsBadCluster(AILootPointsCluster cluster)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DE7 token=0x6001DE7 RVA=0x1576170");
    }

    [Token(Token = "0x6001DE8")]
    [Address(RVA = "0x15761D0", Offset = "0x1574BD0", VA = "0x1815761D0")]
    private bool ShallKeepZoneOnSpawn()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DE8 token=0x6001DE8 RVA=0x15761D0");
    }

    [Token(Token = "0x6001DE9")]
    [Address(RVA = "0x1576290", Offset = "0x1574C90", VA = "0x181576290")]
    private bool HaveUnlootedClusters(int connectionGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DE9 token=0x6001DE9 RVA=0x1576290");
    }

    [Token(Token = "0x6001DEA")]
    [Address(RVA = "0x1576540", Offset = "0x1574F40", VA = "0x181576540")]
    private bool InLootClusterRadius(float sqrRadiusMultiplier = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DEA token=0x6001DEA RVA=0x1576540");
    }

    [Token(Token = "0x6001DEB")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "61")]
    protected override AICoreActionEnd EndDeadBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DEB token=0x6001DEB RVA=0xF21D40");
    }

    [Token(Token = "0x6001DEC")]
    [Address(RVA = "0x15766F0", Offset = "0x15750F0", VA = "0x1815766F0", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DEC token=0x6001DEC RVA=0x15766F0");
    }

    [Token(Token = "0x6001DED")]
    [Address(RVA = "0x1576AC0", Offset = "0x15754C0", VA = "0x181576AC0", Slot = "19")]
    protected override AICoreActionEnd EndGoToLootPointNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DED token=0x6001DED RVA=0x1576AC0");
    }

    [Token(Token = "0x6001DEE")]
    [Address(RVA = "0x1576DA0", Offset = "0x15757A0", VA = "0x181576DA0", Slot = "59")]
    protected override AICoreActionEnd EndGoToCoverPointTactical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DEE token=0x6001DEE RVA=0x1576DA0");
    }

    [Token(Token = "0x6001DEF")]
    [Address(RVA = "0x15771A0", Offset = "0x1575BA0", VA = "0x1815771A0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DEF token=0x6001DEF RVA=0x15771A0");
    }

    [Token(Token = "0x6001DF0")]
    [Address(RVA = "0x1577650", Offset = "0x1576050", VA = "0x181577650", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DF0 token=0x6001DF0 RVA=0x1577650");
    }

    [Token(Token = "0x6001DF1")]
    [Address(RVA = "0x1577730", Offset = "0x1576130", VA = "0x181577730", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DF1 token=0x6001DF1 RVA=0x1577730");
    }
}
