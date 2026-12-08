// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Diz.Binding;
using Il2CppDummyDll;

namespace Bsg.GameSettings;

[Serializable]
[Token(Token = "0x2000006")]
public abstract class GameSetting<T> : IGameSetting, IBindable<T>
{
    [Token(Token = "0x2000007")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass22_0
    {
        [Token(Token = "0x400000B")]
        [FieldOffset(Offset = "0x0")]
        public Func<T, T> preProcessor;

        [Token(Token = "0x6000030")]
        public _003C_003Ec__DisplayClass22_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000030 token=0x6000030 RVA=unavailable");
        }

        [Token(Token = "0x6000031")]
        internal Task<T> _003C_002Ector_003Eb__0(T value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000031 token=0x6000031 RVA=unavailable");
        }
    }

    [Token(Token = "0x4000006")]
    [FieldOffset(Offset = "0x0")]
    protected static readonly Type SettingType;

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0x0")]
    protected static readonly bool IsNullable;

    [Token(Token = "0x4000008")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly string Key__BackingField;

    [Token(Token = "0x4000009")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool IsAvailableToEdit__BackingField;

    [Token(Token = "0x400000A")]
    [FieldOffset(Offset = "0x0")]
    private readonly Func<T, Task<T>> _asyncPreProcessor;

    [Token(Token = "0x17000007")]
    public string Key
    {
        [Token(Token = "0x6000017")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=unavailable"); }
    }

    [Token(Token = "0x17000008")]
    public bool IsAvailableToEdit
    {
        [Token(Token = "0x6000018")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=unavailable"); }
        [Token(Token = "0x6000019")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=unavailable"); }
    }

    [Token(Token = "0x17000009")]
    public T Value
    {
        [Token(Token = "0x600001A")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=unavailable"); }
        [Token(Token = "0x600001B")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=unavailable"); }
    }

    [Token(Token = "0x1700000A")]
    private object Bsg_002EGameSettings_002EIGameSetting_002EObjectValue
    {
        [Token(Token = "0x600001C")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=unavailable"); }
        [Token(Token = "0x600001D")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=unavailable"); }
    }

    [Token(Token = "0x1700000B")]
    private Type Bsg_002EGameSettings_002EIGameSetting_002EObjectType
    {
        [Token(Token = "0x600001E")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001E token=0x600001E RVA=unavailable"); }
    }

    [Token(Token = "0x600001F")]
    public abstract T GetValue();

    [Token(Token = "0x6000020")]
    public abstract Task SetValue(T value);

    [Token(Token = "0x6000021")]
    private bool Bsg_002EGameSettings_002EIGameSetting_002EHasSameValue(IGameSetting other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000021 token=0x6000021 RVA=unavailable");
    }

    [Token(Token = "0x6000022")]
    private void Bsg_002EGameSettings_002EIGameSetting_002ETakeValueFrom(IGameSetting other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000022 token=0x6000022 RVA=unavailable");
    }

    [Token(Token = "0x6000023")]
    protected GameSetting(string key, Func<T, T> preProcessor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000023 token=0x6000023 RVA=unavailable");
    }

    [Token(Token = "0x6000024")]
    protected GameSetting(string key, Func<T, Task<T>> asyncPreProcessor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000024 token=0x6000024 RVA=unavailable");
    }

    [Token(Token = "0x6000025")]
    protected Task<T> PreProcessValue(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000025 token=0x6000025 RVA=unavailable");
    }

    [Token(Token = "0x6000026")]
    public abstract bool HasSameValue(GameSetting<T> other);

    [Token(Token = "0x6000027")]
    public abstract void TakeValueFrom(GameSetting<T> other);

    [Token(Token = "0x6000028")]
    public abstract Action Bind(Action<T> handler);

    [Token(Token = "0x6000029")]
    public abstract Action Subscribe(Action<T> handler);

    [Token(Token = "0x600002A")]
    public abstract Action BindWithoutValue(ICheckChanges handler);

    [Token(Token = "0x600002B")]
    public abstract void ResetToDefault();

    [Token(Token = "0x600002C")]
    public abstract void ForceApply();

    [Token(Token = "0x600002D")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002D token=0x600002D RVA=unavailable");
    }

    [Token(Token = "0x600002E")]
    public static implicit operator T(GameSetting<T> setting)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002E token=0x600002E RVA=unavailable");
    }

    [Token(Token = "0x600002F")]
    static GameSetting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002F token=0x600002F RVA=unavailable");
    }
}
