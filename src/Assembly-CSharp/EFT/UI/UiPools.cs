// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.Jobs;
using EFT.AssetsManager;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003668")]
public sealed class UiPools : MonoBehaviourSingleton<UiPools>
{
    [Token(Token = "0x2003669")]
    private readonly struct PoolDescriptor
    {
        [Token(Token = "0x40116B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public readonly string Path;

        [Token(Token = "0x40116B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public readonly int InitialCount;

        [Token(Token = "0x6014D93")]
        [Address(RVA = "0x14221A0", Offset = "0x1420BA0", VA = "0x1814221A0")]
        public PoolDescriptor(string layoutName, int initialCount)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D93 token=0x6014D93 RVA=0x14221A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200366A")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x40116B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40116B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40116B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public UiPools _003C_003E4__this;

        [Token(Token = "0x40116B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6014D94")]
        [Address(RVA = "0x1422250", Offset = "0x1420C50", VA = "0x181422250", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D94 token=0x6014D94 RVA=0x1422250");
        }

        [Token(Token = "0x6014D95")]
        [Address(RVA = "0x1422530", Offset = "0x1420F30", VA = "0x181422530", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D95 token=0x6014D95 RVA=0x1422530");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200366B")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x40116B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40116BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40116BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public UiPools _003C_003E4__this;

        [Token(Token = "0x40116BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public YieldDelegate yield;

        [Token(Token = "0x40116BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private PoolDescriptor[] _003C_003E7__wrap1;

        [Token(Token = "0x40116BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x40116BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private PoolDescriptor _003Cdescriptor_003E5__4;

        [Token(Token = "0x40116C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private string _003Ckey_003E5__5;

        [Token(Token = "0x40116C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private ResourceRequest _003CloadingOperation_003E5__6;

        [Token(Token = "0x40116C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6014D96")]
        [Address(RVA = "0x1422590", Offset = "0x1420F90", VA = "0x181422590", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D96 token=0x6014D96 RVA=0x1422590");
        }

        [Token(Token = "0x6014D97")]
        [Address(RVA = "0x1422F50", Offset = "0x1421950", VA = "0x181422F50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D97 token=0x6014D97 RVA=0x1422F50");
        }
    }

    [Token(Token = "0x40116B1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly PoolDescriptor[] _poolDescriptors;

    [Token(Token = "0x40116B2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Dictionary<string, TaskCompletionSource<IAssetPool>> _pools;

    [Token(Token = "0x6014D8E")]
    [Address(RVA = "0x14203B0", Offset = "0x141EDB0", VA = "0x1814203B0")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__3))]
    public Task Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D8E token=0x6014D8E RVA=0x14203B0");
    }

    [Token(Token = "0x6014D8F")]
    [Address(RVA = "0x1420560", Offset = "0x141EF60", VA = "0x181420560")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__4))]
    private Task Init(YieldDelegate yield)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D8F token=0x6014D8F RVA=0x1420560");
    }

    [Token(Token = "0x6014D90")]
    [CanBeNull]
    public T GetGameObject<T>(string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D90 token=0x6014D90 RVA=unavailable");
    }

    [Token(Token = "0x6014D91")]
    [Address(RVA = "0x1420780", Offset = "0x141F180", VA = "0x181420780", Slot = "5")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D91 token=0x6014D91 RVA=0x1420780");
    }

    [Token(Token = "0x6014D92")]
    [Address(RVA = "0x1420B40", Offset = "0x141F540", VA = "0x181420B40")]
    public UiPools()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014D92 token=0x6014D92 RVA=0x1420B40");
    }
}
