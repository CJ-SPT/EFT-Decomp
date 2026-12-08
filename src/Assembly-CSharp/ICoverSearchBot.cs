// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200013F")]
public interface ICoverSearchBot
{
    [Token(Token = "0x17000220")]
    WildSpawnType Type
    {
        [Token(Token = "0x60007F0")]
        get;
    }

    [Token(Token = "0x17000221")]
    Vector3 Position
    {
        [Token(Token = "0x60007F1")]
        get;
    }

    [Token(Token = "0x17000222")]
    EnemyInfo GoalEnemy
    {
        [Token(Token = "0x60007F2")]
        get;
    }

    [Token(Token = "0x17000223")]
    BotSettingsComponents Settings
    {
        [Token(Token = "0x60007F3")]
        get;
    }

    [Token(Token = "0x17000224")]
    IBossToFollow BossToFollow
    {
        [Token(Token = "0x60007F4")]
        get;
    }

    [Token(Token = "0x17000225")]
    ICoversData Covers
    {
        [Token(Token = "0x60007F5")]
        get;
    }

    [Token(Token = "0x17000226")]
    int Id
    {
        [Token(Token = "0x60007F6")]
        get;
    }

    [Token(Token = "0x17000227")]
    bool IsDamaged
    {
        [Token(Token = "0x60007F7")]
        get;
    }

    [Token(Token = "0x17000228")]
    BotGrenadeController BotGrenadeController
    {
        [Token(Token = "0x60007F8")]
        get;
    }

    [Token(Token = "0x17000229")]
    LayerMask LookSensorMask
    {
        [Token(Token = "0x60007F9")]
        get;
    }

    [Token(Token = "0x1700022A")]
    CustomNavigationPoint CurCustomCoverPoint
    {
        [Token(Token = "0x60007FA")]
        get;
    }

    [Token(Token = "0x1700022B")]
    StandartBotBrain Brain
    {
        [Token(Token = "0x60007FB")]
        get;
    }

    [Token(Token = "0x1700022C")]
    CustomNavigationPoint LastCover
    {
        [Token(Token = "0x60007FC")]
        get;
    }

    [Token(Token = "0x1700022D")]
    int ConnectionGroupId
    {
        [Token(Token = "0x60007FD")]
        get;
    }

    [Token(Token = "0x60007FE")]
    HashSet<Vector3> CarePositions();

    [Token(Token = "0x60007FF")]
    List<NavGraphVoxelSimple> GetVoxelesInRadius(int step);

    [Token(Token = "0x6000800")]
    float MaxShootDist();

    [Token(Token = "0x6000801")]
    NavGraphVoxelSimple GetVoxelSafe(Vector3 centerPos);

    [Token(Token = "0x6000802")]
    void SetLastSearchDebug(DebugCoverFindGraphSearchData debug);

    [Token(Token = "0x6000803")]
    bool IsCurrentPointGood(CoverSearchType dataSearchType, CoverSearchData data, out CustomNavigationPoint point);

    [Token(Token = "0x6000804")]
    List<NavGraphVoxelSimple> GetVoxelesExtended(Vector3 pos, int r, bool onlyWithPoints = false);

    [Token(Token = "0x6000805")]
    GroupPoint GetClosest(Vector3 pos, int botCGid);

    [Token(Token = "0x6000806")]
    GroupPoint GetClosestsPointVoxelesExtended(Vector3 pos, int rad, int connectionGroup, bool withFoliage = true);
}
