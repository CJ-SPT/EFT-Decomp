// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Threading;
using System.Threading.Tasks;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20007FF")]
public interface IBotProfileCreator
{
    [Token(Token = "0x17000954")]
    bool StartProfilesLoaded
    {
        [Token(Token = "0x60038BD")]
        get;
    }

    [Token(Token = "0x17000955")]
    int BundlesLoading
    {
        [Token(Token = "0x60038BE")]
        get;
    }

    [Token(Token = "0x60038BC")]
    Task<Profile> CreateProfile(BotCreationData data, CancellationToken cancellationToken, bool withDelete);

    [Token(Token = "0x60038BF")]
    void FillBackupProfilesData(DebugBotProfilesStructContainer resultCache);

    [Token(Token = "0x60038C0")]
    void AddToTargetBackup(BotDifficulty difficulty, WildSpawnType role, int count);
}
