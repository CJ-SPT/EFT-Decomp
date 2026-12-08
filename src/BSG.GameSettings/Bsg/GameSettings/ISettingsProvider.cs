// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Threading.Tasks;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace Bsg.GameSettings;

[Token(Token = "0x2000016")]
public interface ISettingsProvider
{
    [Token(Token = "0x6000078")]
    Task<T> Load<T>([NotNull] T settingsGroup)
        where T : SettingsGroup<T>;

    [Token(Token = "0x6000079")]
    Task Save<T>([NotNull] T settingsGroup)
        where T : SettingsGroup<T>;
}
