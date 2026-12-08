// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Game.Spawning;

[Token(Token = "0x2003231")]
public interface ISpawnPoint : IPositionPoint
{
    [Token(Token = "0x170030DF")]
    string Id
    {
        [Token(Token = "0x60130BA")]
        get;
    }

    [Token(Token = "0x170030E0")]
    string Name
    {
        [Token(Token = "0x60130BB")]
        get;
    }

    [Token(Token = "0x170030E1")]
    bool SpawnBlocked
    {
        [Token(Token = "0x60130BC")]
        get;
        [Token(Token = "0x60130BD")]
        set;
    }

    [Token(Token = "0x170030E2")]
    new Vector3 Position
    {
        [Token(Token = "0x60130BE")]
        get;
    }

    [Token(Token = "0x170030E3")]
    Quaternion Rotation
    {
        [Token(Token = "0x60130BF")]
        get;
    }

    [Token(Token = "0x170030E4")]
    EPlayerSideMask Sides
    {
        [Token(Token = "0x60130C0")]
        get;
    }

    [Token(Token = "0x170030E5")]
    ESpawnCategoryMask Categories
    {
        [Token(Token = "0x60130C1")]
        get;
    }

    [Token(Token = "0x170030E6")]
    string Infiltration
    {
        [Token(Token = "0x60130C2")]
        get;
    }

    [Token(Token = "0x170030E7")]
    string BotZoneName
    {
        [Token(Token = "0x60130C3")]
        get;
    }

    [Token(Token = "0x170030E8")]
    bool IsSnipeZone
    {
        [Token(Token = "0x60130C4")]
        get;
    }

    [Token(Token = "0x170030E9")]
    float DelayToCanSpawnSec
    {
        [Token(Token = "0x60130C5")]
        get;
    }

    [Token(Token = "0x170030EA")]
    float NextBornTime
    {
        [Token(Token = "0x60130C6")]
        get;
        [Token(Token = "0x60130C7")]
        set;
    }

    [Token(Token = "0x170030EB")]
    int CorePointId
    {
        [Token(Token = "0x60130C8")]
        get;
        [Token(Token = "0x60130C9")]
        set;
    }

    [Token(Token = "0x170030EC")]
    ISpawnPointCollider Collider
    {
        [Token(Token = "0x60130CA")]
        get;
    }

    [Token(Token = "0x60130CB")]
    float CalcMultiSpawnDelay(float additionalDelay, BotCreationData creationData);

    [Token(Token = "0x60130CC")]
    void Dispose();

    [Token(Token = "0x60130CD")]
    bool IsNotCollidedArtillery(ArtilleryShellingControllerServer artilleryShelling);

    [Token(Token = "0x60130CE")]
    bool IsInPlayersIndividualLimits(BotCreationData creationData);

    [Token(Token = "0x60130CF")]
    void IncreaseUsedPlayerSpawnsForNearestPlayer(BotCreationData creationData);
}
