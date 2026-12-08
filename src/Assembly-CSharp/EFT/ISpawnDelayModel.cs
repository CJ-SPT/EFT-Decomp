// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001889")]
public interface ISpawnDelayModel
{
    [Token(Token = "0x170017F8")]
    int Count
    {
        [Token(Token = "0x6009C79")]
        get;
    }

    [Token(Token = "0x170017F9")]
    BotCreationData Data
    {
        [Token(Token = "0x6009C7A")]
        get;
    }

    [Token(Token = "0x170017FA")]
    bool CanBeRemoved
    {
        [Token(Token = "0x6009C7B")]
        get;
    }

    [Token(Token = "0x170017FB")]
    float CreatedTime
    {
        [Token(Token = "0x6009C7C")]
        get;
    }

    [Token(Token = "0x170017FC")]
    float LastCheckTime
    {
        [Token(Token = "0x6009C7D")]
        get;
        [Token(Token = "0x6009C7E")]
        set;
    }

    [Token(Token = "0x170017FD")]
    SpawnDelaysService.ERemoveDelayReason RemoveReason
    {
        [Token(Token = "0x6009C7F")]
        get;
        [Token(Token = "0x6009C80")]
        set;
    }

    [Token(Token = "0x6009C81")]
    void OnDelayFinished();

    [Token(Token = "0x6009C82")]
    string ZoneName();
}
