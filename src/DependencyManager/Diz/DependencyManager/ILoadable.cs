// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Diz.Binding;
using Il2CppDummyDll;

namespace Diz.DependencyManager;

[Token(Token = "0x2000010")]
public interface ILoadable
{
    [Token(Token = "0x17000006")]
    BindableState<ELoadState> LoadState
    {
        [Token(Token = "0x6000034")]
        get;
    }

    [Token(Token = "0x17000007")]
    float Progress
    {
        [Token(Token = "0x6000037")]
        get;
    }

    [Token(Token = "0x17000008")]
    string Key
    {
        [Token(Token = "0x6000038")]
        get;
    }

    [Token(Token = "0x17000009")]
    IEnumerable<string> DependencyKeys
    {
        [Token(Token = "0x6000039")]
        get;
    }

    [Token(Token = "0x6000035")]
    void Load();

    [Token(Token = "0x6000036")]
    void Unload();
}
