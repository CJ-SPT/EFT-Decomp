// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace Bsg.GameSettings;

[Token(Token = "0x2000015")]
public sealed class SettingsPreset<T>
    where T : SettingsGroup<T>, new()
{
    [Token(Token = "0x4000026")]
    [FieldOffset(Offset = "0x0")]
    private readonly ISettingsProvider _provider;

    [Token(Token = "0x4000027")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly string Name__BackingField;

    [Token(Token = "0x1700000E")]
    public string Name
    {
        [Token(Token = "0x6000074")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000074 token=0x6000074 RVA=unavailable"); }
    }

    [Token(Token = "0x6000075")]
    public SettingsPreset(string name, ISettingsProvider provider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000075 token=0x6000075 RVA=unavailable");
    }

    [Token(Token = "0x6000076")]
    public Task<T> Load(T settingsGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000076 token=0x6000076 RVA=unavailable");
    }

    [Token(Token = "0x6000077")]
    public Task Save(T settingsGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000077 token=0x6000077 RVA=unavailable");
    }
}
