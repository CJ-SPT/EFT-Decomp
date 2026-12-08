// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Bsg.GameSettings.Json;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace Bsg.GameSettings;

[Token(Token = "0x2000005")]
[JsonConverter(typeof(GameSettingsJsonConverter))]
public interface IGameSetting
{
    [Token(Token = "0x17000003")]
    string Key
    {
        [Token(Token = "0x600000E")]
        get;
    }

    [Token(Token = "0x17000004")]
    bool IsAvailableToEdit
    {
        [Token(Token = "0x600000F")]
        get;
        [Token(Token = "0x6000010")]
        set;
    }

    [Token(Token = "0x17000005")]
    object ObjectValue
    {
        [Token(Token = "0x6000011")]
        get;
        [Token(Token = "0x6000012")]
        set;
    }

    [Token(Token = "0x17000006")]
    Type ObjectType
    {
        [Token(Token = "0x6000013")]
        get;
    }

    [Token(Token = "0x6000014")]
    bool HasSameValue(IGameSetting other);

    [Token(Token = "0x6000015")]
    void TakeValueFrom(IGameSetting other);

    [Token(Token = "0x6000016")]
    void ForceApply();
}
