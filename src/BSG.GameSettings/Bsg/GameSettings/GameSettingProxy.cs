// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Diz.Binding;
using Il2CppDummyDll;

namespace Bsg.GameSettings;

[Token(Token = "0x200000B")]
public sealed class GameSettingProxy<TBaseSetting, TProperty> : GameSetting<TProperty>
{
    [Token(Token = "0x200000C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass13_0
    {
        [Token(Token = "0x4000017")]
        [FieldOffset(Offset = "0x0")]
        public GameSettingProxy<TBaseSetting, TProperty> _003C_003E4__this;

        [Token(Token = "0x4000018")]
        [FieldOffset(Offset = "0x0")]
        public Action<TProperty> handler;

        [Token(Token = "0x600004E")]
        public _003C_003Ec__DisplayClass13_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004E token=0x600004E RVA=unavailable");
        }

        [Token(Token = "0x600004F")]
        internal void _003CGetSubscriber_003Eb__0(TBaseSetting baseValue)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004F token=0x600004F RVA=unavailable");
        }
    }

    [Token(Token = "0x4000014")]
    [FieldOffset(Offset = "0x0")]
    private readonly Func<TBaseSetting, TProperty> _propertyGetter;

    [Token(Token = "0x4000015")]
    [FieldOffset(Offset = "0x0")]
    private readonly Func<TProperty, Task> _propertySetter;

    [Token(Token = "0x4000016")]
    [FieldOffset(Offset = "0x0")]
    private readonly GameSetting<TBaseSetting> _baseSetting;

    [Token(Token = "0x6000043")]
    public GameSettingProxy(
        GameSetting<TBaseSetting> baseSetting,
        Func<TBaseSetting, TProperty> propertyGetter,
        Func<TProperty, Task> propertySetter
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000043 token=0x6000043 RVA=unavailable");
    }

    [Token(Token = "0x6000044")]
    public override TProperty GetValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000044 token=0x6000044 RVA=unavailable");
    }

    [Token(Token = "0x6000045")]
    public override Task SetValue(TProperty value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000045 token=0x6000045 RVA=unavailable");
    }

    [Token(Token = "0x6000046")]
    public override void TakeValueFrom(GameSetting<TProperty> other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000046 token=0x6000046 RVA=unavailable");
    }

    [Token(Token = "0x6000047")]
    public override Action Bind(Action<TProperty> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000047 token=0x6000047 RVA=unavailable");
    }

    [Token(Token = "0x6000048")]
    public override Action Subscribe(Action<TProperty> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000048 token=0x6000048 RVA=unavailable");
    }

    [Token(Token = "0x6000049")]
    public override Action BindWithoutValue(ICheckChanges handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000049 token=0x6000049 RVA=unavailable");
    }

    [Token(Token = "0x600004A")]
    public override void ResetToDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004A token=0x600004A RVA=unavailable");
    }

    [Token(Token = "0x600004B")]
    public override void ForceApply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004B token=0x600004B RVA=unavailable");
    }

    [Token(Token = "0x600004C")]
    public override bool HasSameValue(GameSetting<TProperty> other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004C token=0x600004C RVA=unavailable");
    }

    [Token(Token = "0x600004D")]
    private Action<TBaseSetting> GetSubscriber(Action<TProperty> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004D token=0x600004D RVA=unavailable");
    }
}
