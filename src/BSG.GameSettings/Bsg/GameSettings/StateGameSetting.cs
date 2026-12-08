// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.Binding;
using Il2CppDummyDll;

namespace Bsg.GameSettings;

[Serializable]
[Token(Token = "0x2000008")]
public class StateGameSetting<T> : GameSetting<T>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000009")]
    [CompilerGenerated]
    private struct _003CSetValue_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x400000E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400000F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000010")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public StateGameSetting<T> _003C_003E4__this;

        [Token(Token = "0x4000011")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public T value;

        [Token(Token = "0x4000012")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private BindableState<T> _003C_003E7__wrap1;

        [Token(Token = "0x4000013")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<T> _003C_003Eu__1;

        [Token(Token = "0x600003E")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003E token=0x600003E RVA=unavailable");
        }

        [Token(Token = "0x600003F")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003F token=0x600003F RVA=unavailable");
        }
    }

    [Token(Token = "0x400000C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly BindableState<T> _internalState;

    [Token(Token = "0x400000D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private T _defaultValue;

    [Token(Token = "0x6000032")]
    public override T GetValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000032 token=0x6000032 RVA=unavailable");
    }

    [Token(Token = "0x6000033")]
    [AsyncStateMachine(typeof(StateGameSetting<>._003CSetValue_003Ed__3))]
    public override Task SetValue(T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000033 token=0x6000033 RVA=unavailable");
    }

    [Token(Token = "0x6000034")]
    internal StateGameSetting(string key, T defaultValue, Func<T, Task<T>> asyncPreProcessor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000034 token=0x6000034 RVA=unavailable");
    }

    [Token(Token = "0x6000035")]
    internal StateGameSetting(string key, T defaultValue, Func<T, T> preProcessor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000035 token=0x6000035 RVA=unavailable");
    }

    [Token(Token = "0x6000036")]
    private void Init(T defaultValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000036 token=0x6000036 RVA=unavailable");
    }

    [Token(Token = "0x6000037")]
    public override bool HasSameValue(GameSetting<T> other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000037 token=0x6000037 RVA=unavailable");
    }

    [Token(Token = "0x6000038")]
    public override void TakeValueFrom(GameSetting<T> other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000038 token=0x6000038 RVA=unavailable");
    }

    [Token(Token = "0x6000039")]
    public override Action Bind(Action<T> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000039 token=0x6000039 RVA=unavailable");
    }

    [Token(Token = "0x600003A")]
    public override Action Subscribe(Action<T> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003A token=0x600003A RVA=unavailable");
    }

    [Token(Token = "0x600003B")]
    public override Action BindWithoutValue(ICheckChanges handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003B token=0x600003B RVA=unavailable");
    }

    [Token(Token = "0x600003C")]
    public sealed override void ResetToDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003C token=0x600003C RVA=unavailable");
    }

    [Token(Token = "0x600003D")]
    public override void ForceApply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003D token=0x600003D RVA=unavailable");
    }
}
