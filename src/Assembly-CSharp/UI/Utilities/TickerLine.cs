// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace UI.Utilities;

[Token(Token = "0x2000FC4")]
public sealed class TickerLine : MonoBehaviour
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000FC5")]
    [CompilerGenerated]
    private struct _003CProcess_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x4006272")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4006273")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4006274")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TickerLine _003C_003E4__this;

        [Token(Token = "0x4006275")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003Ctoken_003E5__2;

        [Token(Token = "0x4006276")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private float _003CcontentSize_003E5__3;

        [Token(Token = "0x4006277")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        private float _003CboundsSize_003E5__4;

        [Token(Token = "0x4006278")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4006279")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x6006A6C")]
        [Address(RVA = "0x2137A70", Offset = "0x2136470", VA = "0x182137A70", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A6C token=0x6006A6C RVA=0x2137A70");
        }

        [Token(Token = "0x6006A6D")]
        [Address(RVA = "0x2138110", Offset = "0x2136B10", VA = "0x182138110", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A6D token=0x6006A6D RVA=0x2138110");
        }
    }

    [Token(Token = "0x400626B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private RectTransform _bounds;

    [Token(Token = "0x400626C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private RectTransform _content;

    [Token(Token = "0x400626D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _startTime;

    [Token(Token = "0x400626E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    [SerializeField]
    private float _force;

    [Token(Token = "0x400626F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private bool _autoStart;

    [Token(Token = "0x4006270")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x39")]
    private bool _isEnable;

    [Token(Token = "0x4006271")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private CancellationTokenSource _tokenSrc;

    [Token(Token = "0x6006A64")]
    [Address(RVA = "0x21371B0", Offset = "0x2135BB0", VA = "0x1821371B0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A64 token=0x6006A64 RVA=0x21371B0");
    }

    [Token(Token = "0x6006A65")]
    [Address(RVA = "0x21371C0", Offset = "0x2135BC0", VA = "0x1821371C0")]
    public void StartProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A65 token=0x6006A65 RVA=0x21371C0");
    }

    [Token(Token = "0x6006A66")]
    [Address(RVA = "0x2137640", Offset = "0x2136040", VA = "0x182137640")]
    public void StopProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A66 token=0x6006A66 RVA=0x2137640");
    }

    [Token(Token = "0x6006A67")]
    [Address(RVA = "0x21377B0", Offset = "0x21361B0", VA = "0x1821377B0")]
    [AsyncStateMachine(typeof(_003CProcess_003Ed__10))]
    private Task Process()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A67 token=0x6006A67 RVA=0x21377B0");
    }

    [Token(Token = "0x6006A68")]
    [Address(RVA = "0x2137970", Offset = "0x2136370", VA = "0x182137970")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A68 token=0x6006A68 RVA=0x2137970");
    }

    [Token(Token = "0x6006A69")]
    [Address(RVA = "0x2137980", Offset = "0x2136380", VA = "0x182137980")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A69 token=0x6006A69 RVA=0x2137980");
    }

    [Token(Token = "0x6006A6A")]
    [Address(RVA = "0x2137990", Offset = "0x2136390", VA = "0x182137990")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A6A token=0x6006A6A RVA=0x2137990");
    }

    [Token(Token = "0x6006A6B")]
    [Address(RVA = "0x2137A10", Offset = "0x2136410", VA = "0x182137A10")]
    public TickerLine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A6B token=0x6006A6B RVA=0x2137A10");
    }
}
