// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace Bsg.GameSettings;

[Token(Token = "0x2000014")]
public interface IPresetManager<T>
    where T : SettingsGroup<T>, new()
{
    [Token(Token = "0x1700000D")]
    IReadOnlyList<SettingsPreset<T>> Presets
    {
        [Token(Token = "0x6000070")]
        get;
    }

    [Token(Token = "0x6000071")]
    Task RefreshPresetList();

    [Token(Token = "0x6000072")]
    Task<SettingsPreset<T>> CreateNewPreset(string name, T settingsGroup);

    [Token(Token = "0x6000073")]
    Task RemovePreset(SettingsPreset<T> preset);
}
