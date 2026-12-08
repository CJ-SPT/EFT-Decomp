// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.Binding;
using Il2CppDummyDll;

namespace Bsg.GameSettings;

[Serializable]
[Token(Token = "0x200000D")]
public sealed class ListGameSetting<TType> : GameSetting<List<TType>>
{
    [Token(Token = "0x200000E")]
    public delegate bool EqualityCheck(TType x, TType y);

    [Token(Token = "0x200000F")]
    public delegate TType CopyItem(TType item);

    [Serializable]
    [Token(Token = "0x2000010")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400001D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400001E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static CopyItem _003C_003E9__6_0;

        [Token(Token = "0x6000063")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000063 token=0x6000063 RVA=unavailable");
        }

        [Token(Token = "0x6000064")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000064 token=0x6000064 RVA=unavailable");
        }

        [Token(Token = "0x6000065")]
        internal TType _003C_002Ector_003Eb__6_0(TType item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000065 token=0x6000065 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000011")]
    [CompilerGenerated]
    private struct _003CSetValue_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x400001F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000020")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000021")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ListGameSetting<TType> _003C_003E4__this;

        [Token(Token = "0x4000022")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public List<TType> value;

        [Token(Token = "0x4000023")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<List<TType>> _003C_003Eu__1;

        [Token(Token = "0x6000066")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000066 token=0x6000066 RVA=unavailable");
        }

        [Token(Token = "0x6000067")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000067 token=0x6000067 RVA=unavailable");
        }
    }

    [Token(Token = "0x4000019")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly BindableEvent<List<TType>> _onListChanged;

    [Token(Token = "0x400001A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly EqualityCheck _equalityCheck;

    [Token(Token = "0x400001B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly CopyItem _copyItem;

    [Token(Token = "0x400001C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private List<TType> _value;

    [Token(Token = "0x6000050")]
    internal ListGameSetting(
        string key,
        [Optional] CopyItem copyItem,
        [Optional] EqualityCheck equalityCheck,
        [Optional] Func<List<TType>, List<TType>> preProcessor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000050 token=0x6000050 RVA=unavailable");
    }

    [Token(Token = "0x6000051")]
    public override List<TType> GetValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000051 token=0x6000051 RVA=unavailable");
    }

    [Token(Token = "0x6000052")]
    [AsyncStateMachine(typeof(ListGameSetting<>._003CSetValue_003Ed__8))]
    public override Task SetValue(List<TType> value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000052 token=0x6000052 RVA=unavailable");
    }

    [Token(Token = "0x6000053")]
    public override bool HasSameValue(GameSetting<List<TType>> other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000053 token=0x6000053 RVA=unavailable");
    }

    [Token(Token = "0x6000054")]
    public override void TakeValueFrom(GameSetting<List<TType>> other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000054 token=0x6000054 RVA=unavailable");
    }

    [Token(Token = "0x6000055")]
    public override Action Bind(Action<List<TType>> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000055 token=0x6000055 RVA=unavailable");
    }

    [Token(Token = "0x6000056")]
    public override Action Subscribe(Action<List<TType>> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000056 token=0x6000056 RVA=unavailable");
    }

    [Token(Token = "0x6000057")]
    public override Action BindWithoutValue(ICheckChanges handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000057 token=0x6000057 RVA=unavailable");
    }

    [Token(Token = "0x6000058")]
    public override void ResetToDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000058 token=0x6000058 RVA=unavailable");
    }

    [Token(Token = "0x6000059")]
    public override void ForceApply()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000059 token=0x6000059 RVA=unavailable");
    }

    [Token(Token = "0x600005A")]
    public TType[] ToArray()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005A token=0x600005A RVA=unavailable");
    }
}
