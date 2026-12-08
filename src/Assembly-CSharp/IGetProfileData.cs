// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x2000817")]
public interface IGetProfileData
{
    [Token(Token = "0x1700096D")]
    EPlayerSide? Side
    {
        [Token(Token = "0x600395E")]
        get;
    }

    [Token(Token = "0x1700096E")]
    BotSpawnParams SpawnParams
    {
        [Token(Token = "0x6003960")]
        get;
        [Token(Token = "0x6003961")]
        set;
    }

    [Token(Token = "0x1700096F")]
    bool KeepZoneOnSpawn
    {
        [Token(Token = "0x6003969")]
        get;
    }

    [Token(Token = "0x600395A")]
    bool TryGetRole(out WildSpawnType role, out BotDifficulty difficulty);

    [Token(Token = "0x600395B")]
    [CanBeNull]
    Profile ChooseProfile(List<Profile> profiles2Select, bool withDelete);

    [Token(Token = "0x600395C")]
    CountTypeBotWave[] PrepareToLoadBackend(int count);

    [Token(Token = "0x600395D")]
    bool IsValidSpawnType(WildSpawnType wildSpawnType);

    [Token(Token = "0x600395F")]
    string GetDebugLocalName();

    [Token(Token = "0x6003962")]
    string GetDebugData();

    [Token(Token = "0x6003963")]
    bool ShallChooseByData();

    [Token(Token = "0x6003964")]
    bool IsBossOrFollowerByTime();

    [Token(Token = "0x6003965")]
    bool IsZeroWave();

    [Token(Token = "0x6003966")]
    bool IsBossOrFollower();

    [Token(Token = "0x6003967")]
    bool IsSpawnOnStart();

    [Token(Token = "0x6003968")]
    bool CanAtZoneByType(BotZone botZone, BotZonesLeaveController botsControllerZonesLeaveController);
}
