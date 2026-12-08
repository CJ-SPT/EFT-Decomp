// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace Bsg.GameSettings;

[Serializable]
[Token(Token = "0x200000A")]
public class EquatableGameSetting<T> : StateGameSetting<T>
    where T : IEquatable<T>
{
    [Token(Token = "0x6000040")]
    internal EquatableGameSetting(string key, T defaultValue, Func<T, Task<T>> asyncPreProcessor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000040 token=0x6000040 RVA=unavailable");
    }

    [Token(Token = "0x6000041")]
    internal EquatableGameSetting(string key, T defaultValue, Func<T, T> preProcessor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000041 token=0x6000041 RVA=unavailable");
    }

    [Token(Token = "0x6000042")]
    public override bool HasSameValue(GameSetting<T> other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000042 token=0x6000042 RVA=unavailable");
    }
}
