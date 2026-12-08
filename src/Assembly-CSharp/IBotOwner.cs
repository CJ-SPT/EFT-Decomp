// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using EFT;
using EFT.HealthSystem;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200024A")]
public interface IBotOwner
{
    [Token(Token = "0x1700034C")]
    WildSpawnType Role
    {
        [Token(Token = "0x6000CE5")]
        get;
    }

    [Token(Token = "0x1700034D")]
    BotDifficulty Difficulty
    {
        [Token(Token = "0x6000CE6")]
        get;
    }

    [Token(Token = "0x1700034E")]
    BotSettings Settings
    {
        [Token(Token = "0x6000CE7")]
        get;
    }

    [Token(Token = "0x1700034F")]
    int Id
    {
        [Token(Token = "0x6000CE8")]
        get;
    }

    [Token(Token = "0x17000350")]
    BotMemory Memory
    {
        [Token(Token = "0x6000CE9")]
        get;
    }

    [Token(Token = "0x17000351")]
    string name
    {
        [Token(Token = "0x6000CEA")]
        get;
    }

    [Token(Token = "0x17000352")]
    StandartBotBrain Brain
    {
        [Token(Token = "0x6000CEB")]
        get;
    }

    [Token(Token = "0x17000353")]
    Vector3 Position
    {
        [Token(Token = "0x6000CEC")]
        get;
    }

    [Token(Token = "0x17000354")]
    Profile Profile
    {
        [Token(Token = "0x6000CED")]
        get;
    }

    [Token(Token = "0x17000355")]
    bool IsDead
    {
        [Token(Token = "0x6000CEE")]
        get;
    }

    [Token(Token = "0x17000356")]
    BotsGroup BotsGroup
    {
        [Token(Token = "0x6000CEF")]
        get;
    }

    [Token(Token = "0x17000357")]
    PatrollingData PatrollingData
    {
        [Token(Token = "0x6000CF0")]
        get;
    }

    [Token(Token = "0x17000358")]
    BotEnemiesController EnemiesController
    {
        [Token(Token = "0x6000CF1")]
        get;
    }

    [Token(Token = "0x17000359")]
    Player GetPlayer
    {
        [Token(Token = "0x6000CF2")]
        get;
    }

    [Token(Token = "0x1700035A")]
    BotAssaultDangerArea AssaultDangerArea
    {
        [Token(Token = "0x6000CF3")]
        get;
    }

    [Token(Token = "0x1700035B")]
    BotBoss Boss
    {
        [Token(Token = "0x6000CF4")]
        get;
    }

    [Token(Token = "0x1700035C")]
    BotWeaponManager WeaponManager
    {
        [Token(Token = "0x6000CF5")]
        get;
    }

    [Token(Token = "0x1700035D")]
    BotMover Mover
    {
        [Token(Token = "0x6000CF6")]
        get;
    }

    [Token(Token = "0x1700035E")]
    EBotState BotState
    {
        [Token(Token = "0x6000CF7")]
        get;
    }

    [Token(Token = "0x1700035F")]
    BotItemTaker ItemTaker
    {
        [Token(Token = "0x6000CF8")]
        get;
    }

    [Token(Token = "0x17000360")]
    AITaskManager AITaskManager
    {
        [Token(Token = "0x6000CF9")]
        get;
    }

    [Token(Token = "0x17000361")]
    BotRequestController BotRequestController
    {
        [Token(Token = "0x6000CFA")]
        get;
    }

    [Token(Token = "0x17000362")]
    BotTalk BotTalk
    {
        [Token(Token = "0x6000CFB")]
        get;
    }

    [Token(Token = "0x17000363")]
    BotHostilityData BotHostilityData
    {
        [Token(Token = "0x6000CFC")]
        get;
    }

    [Token(Token = "0x17000364")]
    BotGameEventsData GameEventsData
    {
        [Token(Token = "0x6000CFD")]
        get;
    }

    [Token(Token = "0x17000365")]
    BotFollower BotFollower
    {
        [Token(Token = "0x6000CFE")]
        get;
    }

    [Token(Token = "0x17000366")]
    IHealthController HealthController
    {
        [Token(Token = "0x6000CFF")]
        get;
    }

    [Token(Token = "0x17000367")]
    BotDeadBodyWork DeadBodyWork
    {
        [Token(Token = "0x6000D00")]
        get;
    }

    [Token(Token = "0x17000368")]
    BotSuppressStationary SuppressStationary
    {
        [Token(Token = "0x6000D01")]
        get;
    }

    [Token(Token = "0x17000369")]
    BotTacticData Tactic
    {
        [Token(Token = "0x6000D02")]
        get;
    }

    [Token(Token = "0x1700036A")]
    BifacialTransform Transform
    {
        [Token(Token = "0x6000D03")]
        get;
    }

    [Token(Token = "0x1700036B")]
    ShootData ShootData
    {
        [Token(Token = "0x6000D04")]
        get;
    }

    [Token(Token = "0x1700036C")]
    BotAssaultBuildingData AssaultBuildingData
    {
        [Token(Token = "0x6000D05")]
        get;
    }

    [Token(Token = "0x1700036D")]
    AICorePoint StartCorePoint
    {
        [Token(Token = "0x6000D07")]
        get;
    }

    [Token(Token = "0x1700036E")]
    BotWarnData WarnData
    {
        [Token(Token = "0x6000D08")]
        get;
    }

    [Token(Token = "0x1700036F")]
    bool HasPathAndNotComplete
    {
        [Token(Token = "0x6000D09")]
        get;
    }

    [Token(Token = "0x17000370")]
    bool isActiveAndEnabled
    {
        [Token(Token = "0x6000D0A")]
        get;
    }

    [Token(Token = "0x17000371")]
    BotDangerPointsData DangerPointsData
    {
        [Token(Token = "0x6000D0B")]
        get;
    }

    [Token(Token = "0x6000D06")]
    bool IsEnemyLookingAtMe(IPlayer player);
}
