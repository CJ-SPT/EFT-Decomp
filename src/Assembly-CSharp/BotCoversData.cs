// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x2000318")]
public class BotCoversData : BotData, ICoversData
{
    [Token(Token = "0x2000319")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass14_0
    {
        [Token(Token = "0x4000FF2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotCoversData _003C_003E4__this;

        [Token(Token = "0x4000FF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float minSDistToEnemy;

        [Token(Token = "0x6001401")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass14_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001401 token=0x6001401 RVA=0x6C2000");
        }

        [Token(Token = "0x6001402")]
        [Address(RVA = "0x8C1990", Offset = "0x8C0390", VA = "0x1808C1990")]
        internal bool _003CGetFreeClosePoint_003Eb__0(GroupPoint p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001402 token=0x6001402 RVA=0x8C1990");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200031A")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass15_0
    {
        [Token(Token = "0x4000FF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Vector3 pos;

        [Token(Token = "0x4000FF5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
        public float sDist;

        [Token(Token = "0x4000FF6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public List<CustomNavigationPoint> list;

        [Token(Token = "0x4000FF7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public BotCoversData _003C_003E4__this;
    }

    [Token(Token = "0x200031B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x4000FF8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotCoversData _003C_003E4__this;

        [Token(Token = "0x4000FF9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CoverLevel coverLvl;

        [Token(Token = "0x4000FFA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public bool checkPlaceID;

        [Token(Token = "0x4000FFB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int? placeId;

        [Token(Token = "0x4000FFC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CoverPointMaster.FriendCloseCoverData? friendCover;

        [Token(Token = "0x4000FFD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public bool checksDistMinToTarget;

        [Token(Token = "0x4000FFE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Vector3? trg;

        [Token(Token = "0x4000FFF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public float sDistMinToTarget;

        [Token(Token = "0x6001403")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001403 token=0x6001403 RVA=0x6C2000");
        }

        [Token(Token = "0x6001404")]
        [Address(RVA = "0x8C1AC0", Offset = "0x8C04C0", VA = "0x1808C1AC0")]
        internal bool _003CClosestGreenPoint_003Eb__0(GroupPoint p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001404 token=0x6001404 RVA=0x8C1AC0");
        }
    }

    [Token(Token = "0x200031C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass18_0
    {
        [Token(Token = "0x4001000")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int? placeId;

        [Token(Token = "0x4001001")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool onlyWithInsideCover;

        [Token(Token = "0x4001002")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float minLvl;

        [Token(Token = "0x4001003")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CoverPointMaster.FriendCloseCoverData? friednData;

        [Token(Token = "0x4001004")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public BotCoversData _003C_003E4__this;

        [Token(Token = "0x6001405")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass18_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001405 token=0x6001405 RVA=0x6C2000");
        }

        [Token(Token = "0x6001406")]
        [Address(RVA = "0x8C1C70", Offset = "0x8C0670", VA = "0x1808C1C70")]
        internal bool _003CFindHidePoint_003Eb__0(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001406 token=0x6001406 RVA=0x8C1C70");
        }
    }

    [Token(Token = "0x200031D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass19_0
    {
        [Token(Token = "0x4001005")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BotCoversData _003C_003E4__this;

        [Token(Token = "0x4001006")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Vector3 trg;

        [Token(Token = "0x4001007")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public float sMinDist;

        [Token(Token = "0x4001008")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Func<GroupPoint, bool> isGood;

        [Token(Token = "0x6001407")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass19_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001407 token=0x6001407 RVA=0x6C2000");
        }

        [Token(Token = "0x6001408")]
        [Address(RVA = "0x8C1DF0", Offset = "0x8C07F0", VA = "0x1808C1DF0")]
        internal bool _003CFindClosestPoint_003Eb__0(GroupPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001408 token=0x6001408 RVA=0x8C1DF0");
        }
    }

    [Token(Token = "0x4000FEA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public IBotOwner LastClosestFriend;

    [Token(Token = "0x4000FEB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public float LastClosestFriendSDist;

    [Token(Token = "0x4000FEC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public CoverFinderAnalyzer CoverFinderAnalyzer;

    [Token(Token = "0x4000FED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private readonly CoverFindGraphFunc _аFindByGraph;

    [Token(Token = "0x4000FEE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly HashSet<Vector3> _carePositionsScratchA;

    [Token(Token = "0x4000FEF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly HashSet<Vector3> _carePositionsScratchB;

    [Token(Token = "0x4000FF0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private bool _carePositionsScratchToggle;

    [Token(Token = "0x4000FF1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [CompilerGenerated]
    private CoverSearchData LastSearchData__BackingField;

    [Token(Token = "0x170004A4")]
    public CoverSearchData LastSearchData
    {
        [Token(Token = "0x60013E4")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060013E4 nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastSearchData__BackingField;
        }
        [Token(Token = "0x60013E5")]
        [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013E5 token=0x60013E5 RVA=0x7226F0"); }
    }

    [Token(Token = "0x170004A5")]
    public int ConnectionGroupId
    {
        [Token(Token = "0x60013FA")]
        [Address(RVA = "0x8BE850", Offset = "0x8BD250", VA = "0x1808BE850", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013FA token=0x60013FA RVA=0x8BE850"); }
    }

    [Token(Token = "0x170004A6")]
    public CustomNavigationPoint LastCustomNavigationPoint
    {
        [Token(Token = "0x60013FB")]
        [Address(RVA = "0x8BE820", Offset = "0x8BD220", VA = "0x1808BE820", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013FB token=0x60013FB RVA=0x8BE820"); }
    }

    [Token(Token = "0x60013E6")]
    [Address(RVA = "0x8BEE80", Offset = "0x8BD880", VA = "0x1808BEE80")]
    public BotCoversData([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013E6 token=0x60013E6 RVA=0x8BEE80");
    }

    [Token(Token = "0x60013E7")]
    [Address(RVA = "0x8BF2A0", Offset = "0x8BDCA0", VA = "0x1808BF2A0", Slot = "10")]
    public virtual HashSet<Vector3> CarePositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013E7 token=0x60013E7 RVA=0x8BF2A0");
    }

    [Token(Token = "0x60013E8")]
    [Address(RVA = "0x8BFD50", Offset = "0x8BE750", VA = "0x1808BFD50")]
    private static void AddCarePositionIfInRange(HashSet<Vector3> positions, Vector3 position, Vector3 botPos, float maxDangerCareDistSqrt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013E8 token=0x60013E8 RVA=0x8BFD50");
    }

    [Token(Token = "0x60013E9")]
    [Address(RVA = "0x8BFE60", Offset = "0x8BE860", VA = "0x1808BFE60")]
    public CustomNavigationPoint GetFreeClosePoint(Vector3 pos, float minSDistToEnemy, bool printErrorLogsIfFail = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013E9 token=0x60013E9 RVA=0x8BFE60");
    }

    [Token(Token = "0x60013EA")]
    [Address(RVA = "0x8BFFD0", Offset = "0x8BE9D0", VA = "0x1808BFFD0")]
    public List<CustomNavigationPoint> GetClosePoints(Vector3 pos, float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013EA token=0x60013EA RVA=0x8BFFD0");
    }

    [Token(Token = "0x60013EB")]
    [Address(RVA = "0x8C0410", Offset = "0x8BEE10", VA = "0x1808C0410")]
    public CustomNavigationPoint ClosestGreenPoint(
        Vector3 pos,
        out float sDist,
        [Optional] [DefaultParameterValue(0f)] float minDistToTarget,
        [Optional] Vector3? trg,
        [Optional] int? placeId,
        [Optional] CoverPointMaster.FriendCloseCoverData? friendCover,
        CoverLevel coverLvl = CoverLevel.Stay,
        bool printErrorLogsIfFail = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013EB token=0x60013EB RVA=0x8C0410");
    }

    [Token(Token = "0x60013EC")]
    [Address(RVA = "0x8C0680", Offset = "0x8BF080", VA = "0x1808C0680")]
    public CustomNavigationPoint GetClosestPoint(
        Vector3 pos,
        [Optional] Func<GroupPoint, bool> goodFunc,
        bool printErrorLogsIfFail = false,
        int maxIterations = 1000
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013EC token=0x60013EC RVA=0x8C0680");
    }

    [Token(Token = "0x60013ED")]
    [Address(RVA = "0x8C06F0", Offset = "0x8BF0F0", VA = "0x1808C06F0")]
    [CanBeNull]
    public CustomNavigationPoint FindHidePoint(
        Vector3 pos,
        float minLvl,
        [Optional] CoverPointMaster.FriendCloseCoverData? friednData,
        [Optional] [DefaultParameterValue(false)] bool onlyWithInsideCover,
        [Optional] int? placeId,
        bool printErrorLogsIfFail = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013ED token=0x60013ED RVA=0x8C06F0");
    }

    [Token(Token = "0x60013EE")]
    [Address(RVA = "0x8C0880", Offset = "0x8BF280", VA = "0x1808C0880")]
    [CanBeNull]
    public CustomNavigationPoint FindClosestPoint(
        Vector3 pos,
        float minDistToTarget,
        Vector3 trg,
        [Optional] [DefaultParameterValue(false)] bool noRestrictions,
        [Optional] Func<GroupPoint, bool> isGood,
        bool printErrorLogsIfFail = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013EE token=0x60013EE RVA=0x8C0880");
    }

    [Token(Token = "0x60013EF")]
    [Address(RVA = "0x8C0A90", Offset = "0x8BF490", VA = "0x1808C0A90")]
    [CanBeNull]
    public List<NavGraphVoxelSimple> GetVoxelesInRadius(int step)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013EF token=0x60013EF RVA=0x8C0A90");
    }

    [Token(Token = "0x60013F0")]
    [Address(RVA = "0x8C0FD0", Offset = "0x8BF9D0", VA = "0x1808C0FD0")]
    [CanBeNull]
    public IBotOwner GetClosestFriend(out float sqrDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F0 token=0x60013F0 RVA=0x8C0FD0");
    }

    [Token(Token = "0x60013F1")]
    [Address(RVA = "0x8C12A0", Offset = "0x8BFCA0", VA = "0x1808C12A0")]
    public float DistToClosestFriend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F1 token=0x60013F1 RVA=0x8C12A0");
    }

    [Token(Token = "0x60013F2")]
    [Address(RVA = "0x8C12E0", Offset = "0x8BFCE0", VA = "0x1808C12E0")]
    public Vector3? ClosestFriendCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F2 token=0x60013F2 RVA=0x8C12E0");
    }

    [Token(Token = "0x60013F3")]
    [Address(RVA = "0x8C1370", Offset = "0x8BFD70", VA = "0x1808C1370")]
    public Vector3? ClosestFriendCoverPoint(Vector3 closeToPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F3 token=0x60013F3 RVA=0x8C1370");
    }

    [Token(Token = "0x60013F4")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F4 token=0x60013F4 RVA=0x6C2000");
    }

    [Token(Token = "0x60013F5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetLong()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F5 token=0x60013F5 RVA=0x6C2000");
    }

    [Token(Token = "0x60013F6")]
    [Address(RVA = "0x7226F0", Offset = "0x7210F0", VA = "0x1807226F0")]
    public void SetLastCoverSearchInfo(CoverSearchData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F6 token=0x60013F6 RVA=0x7226F0");
    }

    [Token(Token = "0x60013F7")]
    [Address(RVA = "0x8C1610", Offset = "0x8C0010", VA = "0x1808C1610")]
    private bool IsGoodBushPoint(GroupPoint point, CoverLevel minCoverLevel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F7 token=0x60013F7 RVA=0x8C1610");
    }

    [Token(Token = "0x60013F8")]
    [Address(RVA = "0x8C1670", Offset = "0x8C0070", VA = "0x1808C1670", Slot = "4")]
    private CustomNavigationPoint ICoversData_002EFindClosestPoint(Vector3 pos, bool noRestrictions, Func<GroupPoint, bool> goodFunc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F8 token=0x60013F8 RVA=0x8C1670");
    }

    [Token(Token = "0x60013F9")]
    [Address(RVA = "0x8C16D0", Offset = "0x8C00D0", VA = "0x1808C16D0", Slot = "5")]
    private CustomNavigationPoint ICoversData_002EGetFreeClosePoint(Vector3 pos, float minSDistToEnemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013F9 token=0x60013F9 RVA=0x8C16D0");
    }

    [Token(Token = "0x60013FC")]
    [Address(RVA = "0x8BEC40", Offset = "0x8BD640", VA = "0x1808BEC40", Slot = "8")]
    public GroupPoint GetClosest(Vector3 center, int connectionGroupId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013FC token=0x60013FC RVA=0x8BEC40");
    }

    [Token(Token = "0x60013FD")]
    [Address(RVA = "0x8C1730", Offset = "0x8C0130", VA = "0x1808C1730", Slot = "9")]
    public GroupPoint GetClosestByClosestsVoxeles(Vector3 center)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013FD token=0x60013FD RVA=0x8C1730");
    }

    [Token(Token = "0x60013FE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013FE token=0x60013FE RVA=0x6C2000");
    }

    [Token(Token = "0x60013FF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013FF token=0x60013FF RVA=0x6C2000");
    }

    [Token(Token = "0x6001400")]
    [Address(RVA = "0x8C1770", Offset = "0x8C0170", VA = "0x1808C1770")]
    [CompilerGenerated]
    private void _003CGetClosePoints_003Eg__AddFromVoxel_007C15_0(NavGraphVoxelSimple voxel, ref _003C_003Ec__DisplayClass15_0 P_1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001400 token=0x6001400 RVA=0x8C1770");
    }
}
