// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using JsonType;

namespace EFT;

[Token(Token = "0x20018B1")]
public interface IRaidSettings<TRaidSettings>
    where TRaidSettings : IRaidSettings<TRaidSettings>
{
    [Token(Token = "0x1700181E")]
    ESideType Side
    {
        [Token(Token = "0x6009D60")]
        get;
    }

    [Token(Token = "0x1700181F")]
    LocationSettings.Location SelectedLocation
    {
        [Token(Token = "0x6009D61")]
        get;
    }

    [Token(Token = "0x17001820")]
    ERaidMode RaidMode
    {
        [Token(Token = "0x6009D62")]
        get;
    }

    [Token(Token = "0x17001821")]
    EPlayersSpawnPlace PlayersSpawnPlace
    {
        [Token(Token = "0x6009D63")]
        get;
        [Token(Token = "0x6009D64")]
        set;
    }

    [Token(Token = "0x17001822")]
    bool CanShowGroupPreview
    {
        [Token(Token = "0x6009D65")]
        get;
    }

    [Token(Token = "0x17001823")]
    int MaxGroupCount
    {
        [Token(Token = "0x6009D66")]
        get;
    }

    [Token(Token = "0x17001824")]
    bool Local
    {
        [Token(Token = "0x6009D67")]
        get;
    }

    [Token(Token = "0x6009D68")]
    EMatchingStatus GetMatchingStatus(int groupCount, EMatchingType matchingType);

    [Token(Token = "0x6009D69")]
    TRaidSettings Clone();

    [Token(Token = "0x6009D6A")]
    void Apply(TRaidSettings raidSettings);

    [Token(Token = "0x6009D6B")]
    void ApplyFromBackend(TRaidSettings raidSettings);

    [Token(Token = "0x6009D6C")]
    object GetUpdateStatusParams();

    [Token(Token = "0x6009D6D")]
    object GetCreateRaidGroupParams();
}
