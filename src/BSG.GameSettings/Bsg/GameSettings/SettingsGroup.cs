// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace Bsg.GameSettings;

[Token(Token = "0x2000018")]
public abstract class SettingsGroup<TThisGroup>
    where TThisGroup : SettingsGroup<TThisGroup>
{
    [Token(Token = "0x2000019")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0<TType>
    {
        [Token(Token = "0x4000029")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<TType, TType> preProcessor;

        [Token(Token = "0x600008A")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008A token=0x600008A RVA=unavailable");
        }

        [Token(Token = "0x600008B")]
        internal Task<TType> _003CRegisterState_003Eb__0(TType value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008B token=0x600008B RVA=unavailable");
        }
    }

    [Token(Token = "0x4000028")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly List<IGameSetting> _settings;

    [Token(Token = "0x600007B")]
    public IList<IGameSetting> GetSettingsList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007B token=0x600007B RVA=unavailable");
    }

    [Token(Token = "0x600007C")]
    public bool HasSameSettings([NotNull] TThisGroup other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007C token=0x600007C RVA=unavailable");
    }

    [Token(Token = "0x600007D")]
    public void TakeSettingsFrom([NotNull] TThisGroup other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007D token=0x600007D RVA=unavailable");
    }

    [Token(Token = "0x600007E")]
    public void ForceApply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007E token=0x600007E RVA=unavailable");
    }

    [Token(Token = "0x600007F")]
    public bool TryForceApplyDiff([NotNull] TThisGroup other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007F token=0x600007F RVA=unavailable");
    }

    [Token(Token = "0x6000080")]
    [NotNull]
    public abstract TThisGroup Clone();

    [Token(Token = "0x6000081")]
    protected TSetting Register<TType, TSetting>([NotNull] TSetting setting)
        where TSetting : GameSetting<TType>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000081 token=0x6000081 RVA=unavailable");
    }

    [Token(Token = "0x6000082")]
    protected GameSetting<TType> Register<TType>([NotNull] GameSetting<TType> setting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000082 token=0x6000082 RVA=unavailable");
    }

    [Token(Token = "0x6000083")]
    protected GameSetting<TType> RegisterEquatable<TType>(
        string key,
        [Optional] TType defaultValue,
        [Optional] Func<TType, TType> preProcessor
    )
        where TType : IEquatable<TType>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000083 token=0x6000083 RVA=unavailable");
    }

    [Token(Token = "0x6000084")]
    protected GameSetting<TType> RegisterEquatable<TType>(string key, TType defaultValue, Func<TType, Task<TType>> preProcessor)
        where TType : IEquatable<TType>
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000084 token=0x6000084 RVA=unavailable");
    }

    [Token(Token = "0x6000085")]
    protected GameSetting<TType> RegisterState<TType>(string key, [Optional] TType defaultValue, [Optional] Func<TType, TType> preProcessor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000085 token=0x6000085 RVA=unavailable");
    }

    [Token(Token = "0x6000086")]
    protected GameSetting<TType> RegisterState<TType>(string key, TType defaultValue, Func<TType, Task<TType>> preProcessor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000086 token=0x6000086 RVA=unavailable");
    }

    [Token(Token = "0x6000087")]
    protected ListGameSetting<TType> RegisterList<TType>(
        string key,
        [Optional] ListGameSetting<TType>.CopyItem copyItem,
        [Optional] ListGameSetting<TType>.EqualityCheck equalityCheck,
        [Optional] Func<List<TType>, List<TType>> preProcessor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000087 token=0x6000087 RVA=unavailable");
    }

    [Token(Token = "0x6000088")]
    [Conditional("DEBUG")]
    private void CheckCompatibility(TThisGroup other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000088 token=0x6000088 RVA=unavailable");
    }

    [Token(Token = "0x6000089")]
    protected SettingsGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000089 token=0x6000089 RVA=unavailable");
    }
}
