// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Bsg.GameSettings;

[Token(Token = "0x2000004")]
public abstract class BaseSettingsController<T> : ISettingsGroupFactory<T>, IDisposable
    where T : SettingsGroup<T>
{
    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x0")]
    protected T Group;

    [Token(Token = "0x4000003")]
    [FieldOffset(Offset = "0x0")]
    protected bool PreviewMode;

    [Token(Token = "0x4000004")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool IsFirstBind__BackingField;

    [Token(Token = "0x4000005")]
    [FieldOffset(Offset = "0x0")]
    private readonly List<Action> _disposableActions;

    [Token(Token = "0x17000001")]
    protected bool IsFirstBind
    {
        [Token(Token = "0x6000003")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000003 token=0x6000003 RVA=unavailable"); }
        [Token(Token = "0x6000004")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=unavailable"); }
    }

    [Token(Token = "0x17000002")]
    public bool IsBound
    {
        [Token(Token = "0x6000005")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=unavailable"); }
    }

    [Token(Token = "0x6000006")]
    public void BindTo(T settingsGroup, bool previewMode = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=unavailable");
    }

    [Token(Token = "0x6000007")]
    protected abstract void CreateBindings();

    [Token(Token = "0x6000008")]
    public abstract T SettingsGroupFactory();

    [Token(Token = "0x6000009")]
    protected void Bind<TType>(GameSetting<TType> gameSetting, Action<TType> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=unavailable");
    }

    [Token(Token = "0x600000A")]
    protected void Subscribe<TType>(GameSetting<TType> gameSetting, Action<TType> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=unavailable");
    }

    [Token(Token = "0x600000B")]
    private void AddDisposable(Action action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=unavailable");
    }

    [Token(Token = "0x600000C")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=unavailable");
    }

    [Token(Token = "0x600000D")]
    protected BaseSettingsController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=unavailable");
    }
}
