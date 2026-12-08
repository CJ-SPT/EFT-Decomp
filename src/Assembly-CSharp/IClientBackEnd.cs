// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.SeasonalPerks;
using Il2CppDummyDll;
using JsonType;

[Token(Token = "0x2000B2B")]
public interface IClientBackEnd<T> : IBackEnd, ILocalizationLoader
    where T : IClientSession
{
    [Token(Token = "0x17000C42")]
    T Session
    {
        [Token(Token = "0x6004F2E")]
        get;
    }

    [Token(Token = "0x6004F2F")]
    Task<T> CreateClientSession();

    [Token(Token = "0x6004F30")]
    Task<EGameMode> GetGameMode(EGameMode? sessionMode);

    [Token(Token = "0x6004F31")]
    Task<CharacterSelectionDataResponse> GetCharacters();

    [Token(Token = "0x6004F32")]
    Task<SeasonalPerksData> GetSeasonalPerks();

    [Token(Token = "0x6004F33")]
    Task<ExtensionsSettings> GetExpansionsSettings();

    [Token(Token = "0x6004F34")]
    Task<ItemTemplates> GetTemplates(ItemTemplates returnInCaseOfCache);

    [Token(Token = "0x6004F35")]
    void RegisterDevice(string email, string activateCode, Callback onFinished);

    [Token(Token = "0x6004F36")]
    Task RegenerateToken();

    [Token(Token = "0x6004F37")]
    Task ValidateVersion();

    [Token(Token = "0x6004F38")]
    Task<Result<ClientLoginResult>> Login(string login, string password);

    [Token(Token = "0x6004F39")]
    Task<BackendMenuLocale> GetMainMenuLocalization(string locale);

    [Token(Token = "0x6004F3A")]
    Task<Dictionary<string, string>> GetLocalization(string locale);

    [Token(Token = "0x6004F3B")]
    Task<Dictionary<string, string>> GetAvailableLanguages();

    [Token(Token = "0x6004F3C")]
    Task Logout();

    [Token(Token = "0x6004F3D")]
    Task Destroy();

    [Token(Token = "0x6004F3E")]
    void EnableDiagnostics(bool webDiagnosticsEnabled);
}
