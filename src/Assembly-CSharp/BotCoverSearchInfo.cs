// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000316")]
public class BotCoverSearchInfo : BotData, ICoverSearchBot
{
    [Token(Token = "0x4000FE6")]
    [FieldOffset(Offset = "0x18")]
    private DebugCoverFindGraphSearchData _lastDebug;

    [Token(Token = "0x4000FE7")]
    [FieldOffset(Offset = "0x20")]
    private DebugCoverFindGraphClosests _lastDebugClosests;

    [Token(Token = "0x4000FE8")]
    [FieldOffset(Offset = "0x28")]
    public int DebugLastCoverDrawSteps;

    [Token(Token = "0x4000FE9")]
    [FieldOffset(Offset = "0x2C")]
    public int DebugLastCoverDrawClosests;

    [Token(Token = "0x17000492")]
    public StandartBotBrain Brain
    {
        [Token(Token = "0x60013C1")]
        [Address(RVA = "0x8BE800", Offset = "0x8BD200", VA = "0x1808BE800", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C1 token=0x60013C1 RVA=0x8BE800"); }
    }

    [Token(Token = "0x17000493")]
    public CustomNavigationPoint LastCover
    {
        [Token(Token = "0x60013C2")]
        [Address(RVA = "0x8BE820", Offset = "0x8BD220", VA = "0x1808BE820", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C2 token=0x60013C2 RVA=0x8BE820"); }
    }

    [Token(Token = "0x17000494")]
    public int ConnectionGroupId
    {
        [Token(Token = "0x60013C3")]
        [Address(RVA = "0x8BE850", Offset = "0x8BD250", VA = "0x1808BE850", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C3 token=0x60013C3 RVA=0x8BE850"); }
    }

    [Token(Token = "0x17000495")]
    public WildSpawnType Type
    {
        [Token(Token = "0x60013C4")]
        [Address(RVA = "0x8BE880", Offset = "0x8BD280", VA = "0x1808BE880", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C4 token=0x60013C4 RVA=0x8BE880"); }
    }

    [Token(Token = "0x17000496")]
    public Vector3 Position
    {
        [Token(Token = "0x60013C5")]
        [Address(RVA = "0x746CE0", Offset = "0x7456E0", VA = "0x180746CE0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C5 token=0x60013C5 RVA=0x746CE0"); }
    }

    [Token(Token = "0x17000497")]
    public DebugCoverFindGraphSearchData LastDebugFunc
    {
        [Token(Token = "0x60013C6")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060013C6 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lastDebug;
        }
    }

    [Token(Token = "0x17000498")]
    public DebugCoverFindGraphClosests LastDebugClosest
    {
        [Token(Token = "0x60013C7")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060013C7 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lastDebugClosests;
        }
    }

    [Token(Token = "0x17000499")]
    public IBossToFollow BossToFollow
    {
        [Token(Token = "0x60013C8")]
        [Address(RVA = "0x8BE8D0", Offset = "0x8BD2D0", VA = "0x1808BE8D0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C8 token=0x60013C8 RVA=0x8BE8D0"); }
    }

    [Token(Token = "0x1700049A")]
    public ICoversData Covers
    {
        [Token(Token = "0x60013C9")]
        [Address(RVA = "0x8BE900", Offset = "0x8BD300", VA = "0x1808BE900", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013C9 token=0x60013C9 RVA=0x8BE900"); }
    }

    [Token(Token = "0x1700049B")]
    public int Id
    {
        [Token(Token = "0x60013CA")]
        [Address(RVA = "0x756B80", Offset = "0x755580", VA = "0x180756B80", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013CA token=0x60013CA RVA=0x756B80"); }
    }

    [Token(Token = "0x1700049C")]
    public bool IsDamaged
    {
        [Token(Token = "0x60013CB")]
        [Address(RVA = "0x8BE920", Offset = "0x8BD320", VA = "0x1808BE920", Slot = "11")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013CB token=0x60013CB RVA=0x8BE920"); }
    }

    [Token(Token = "0x1700049D")]
    public BotGrenadeController BotGrenadeController
    {
        [Token(Token = "0x60013CC")]
        [Address(RVA = "0x8BE9A0", Offset = "0x8BD3A0", VA = "0x1808BE9A0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013CC token=0x60013CC RVA=0x8BE9A0"); }
    }

    [Token(Token = "0x1700049E")]
    public LayerMask LookSensorMask
    {
        [Token(Token = "0x60013CD")]
        [Address(RVA = "0x8BE9D0", Offset = "0x8BD3D0", VA = "0x1808BE9D0", Slot = "13")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013CD token=0x60013CD RVA=0x8BE9D0"); }
    }

    [Token(Token = "0x1700049F")]
    public CustomNavigationPoint CurCustomCoverPoint
    {
        [Token(Token = "0x60013CE")]
        [Address(RVA = "0x8BEA00", Offset = "0x8BD400", VA = "0x1808BEA00", Slot = "14")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013CE token=0x60013CE RVA=0x8BEA00"); }
    }

    [Token(Token = "0x170004A0")]
    public BotSettingsComponents Settings
    {
        [Token(Token = "0x60013CF")]
        [Address(RVA = "0x8BEA30", Offset = "0x8BD430", VA = "0x1808BEA30", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013CF token=0x60013CF RVA=0x8BEA30"); }
    }

    [Token(Token = "0x170004A1")]
    public EnemyInfo GoalEnemy
    {
        [Token(Token = "0x60013D0")]
        [Address(RVA = "0x756F00", Offset = "0x755900", VA = "0x180756F00", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013D0 token=0x60013D0 RVA=0x756F00"); }
    }

    [Token(Token = "0x60013D1")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public BotCoverSearchInfo(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013D1 token=0x60013D1 RVA=0x700780");
    }

    [Token(Token = "0x60013D2")]
    [Address(RVA = "0x8BEA60", Offset = "0x8BD460", VA = "0x1808BEA60", Slot = "18")]
    public HashSet<Vector3> CarePositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013D2 token=0x60013D2 RVA=0x8BEA60");
    }

    [Token(Token = "0x60013D3")]
    [Address(RVA = "0x8BEAA0", Offset = "0x8BD4A0", VA = "0x1808BEAA0", Slot = "19")]
    public List<NavGraphVoxelSimple> GetVoxelesInRadius(int step)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013D3 token=0x60013D3 RVA=0x8BEAA0");
    }

    [Token(Token = "0x60013D4")]
    [Address(RVA = "0x8BEAD0", Offset = "0x8BD4D0", VA = "0x1808BEAD0", Slot = "20")]
    public float MaxShootDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013D4 token=0x60013D4 RVA=0x8BEAD0");
    }

    [Token(Token = "0x60013D5")]
    [Address(RVA = "0x8BEB00", Offset = "0x8BD500", VA = "0x1808BEB00", Slot = "21")]
    public NavGraphVoxelSimple GetVoxelSafe(Vector3 centerPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013D5 token=0x60013D5 RVA=0x8BEB00");
    }

    [Token(Token = "0x60013D6")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30", Slot = "22")]
    public void SetLastSearchDebug(DebugCoverFindGraphSearchData debug)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013D6 token=0x60013D6 RVA=0x759C30");
    }

    [Token(Token = "0x60013D7")]
    [Address(RVA = "0x8BEB50", Offset = "0x8BD550", VA = "0x1808BEB50", Slot = "23")]
    public bool IsCurrentPointGood(CoverSearchType dataSearchType, CoverSearchData data, out CustomNavigationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013D7 token=0x60013D7 RVA=0x8BEB50");
    }

    [Token(Token = "0x60013D8")]
    [Address(RVA = "0x8BEB90", Offset = "0x8BD590", VA = "0x1808BEB90", Slot = "24")]
    public List<NavGraphVoxelSimple> GetVoxelesExtended(Vector3 pos, int r, bool onlyWithPoints = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013D8 token=0x60013D8 RVA=0x8BEB90");
    }

    [Token(Token = "0x60013D9")]
    [Address(RVA = "0x8BEBE0", Offset = "0x8BD5E0", VA = "0x1808BEBE0", Slot = "26")]
    public GroupPoint GetClosestsPointVoxelesExtended(Vector3 pos, int r, int connectionGroup, bool withFoliage)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013D9 token=0x60013D9 RVA=0x8BEBE0");
    }

    [Token(Token = "0x60013DA")]
    [Address(RVA = "0x8BEC40", Offset = "0x8BD640", VA = "0x1808BEC40", Slot = "25")]
    public GroupPoint GetClosest(Vector3 pos, int botCGid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013DA token=0x60013DA RVA=0x8BEC40");
    }

    [Token(Token = "0x60013DB")]
    [Address(RVA = "0x8BEC90", Offset = "0x8BD690", VA = "0x1808BEC90")]
    public void TryDrawGizmosLastSearchDebugByFull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013DB token=0x60013DB RVA=0x8BEC90");
    }

    [Token(Token = "0x60013DC")]
    [Address(RVA = "0x8BECB0", Offset = "0x8BD6B0", VA = "0x1808BECB0")]
    public void TryDrawGizmosLastSearchDebugClosest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013DC token=0x60013DC RVA=0x8BECB0");
    }

    [Token(Token = "0x60013DD")]
    [Address(RVA = "0x8BECD0", Offset = "0x8BD6D0", VA = "0x1808BECD0")]
    public void SetLastSearchClosestsDebug(NetCalcSortedList<GroupPointSearchData> list, Vector3 startPos, CustomNavigationPoint taken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060013DD token=0x60013DD RVA=0x8BECD0");
    }
}
