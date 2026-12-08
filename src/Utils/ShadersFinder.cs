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
using UnityEngine;

[Token(Token = "0x200000E")]
public static class ShadersFinder
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200000F")]
    [CompilerGenerated]
    private struct _003CInitShadersDictionary_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x4000038")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000039")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400003A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private string[] _003C_003E7__wrap1;

        [Token(Token = "0x400003B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x400003C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600003F")]
        [Address(RVA = "0x5961F80", Offset = "0x5960980", VA = "0x185961F80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003F token=0x600003F RVA=0x5961F80");
        }

        [Token(Token = "0x6000040")]
        [Address(RVA = "0x59623D0", Offset = "0x5960DD0", VA = "0x1859623D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000040 token=0x6000040 RVA=0x59623D0");
        }
    }

    [Token(Token = "0x4000036")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<string, Shader> SHADERS;

    [Token(Token = "0x4000037")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static bool _isInited;

    [Token(Token = "0x600003C")]
    [Address(RVA = "0x595FE10", Offset = "0x595E810", VA = "0x18595FE10")]
    static ShadersFinder()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003C token=0x600003C RVA=0x595FE10");
    }

    [Token(Token = "0x600003D")]
    [Address(RVA = "0x5961AF0", Offset = "0x59604F0", VA = "0x185961AF0")]
    [AsyncStateMachine(typeof(_003CInitShadersDictionary_003Ed__3))]
    public static Task InitShadersDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003D token=0x600003D RVA=0x5961AF0");
    }

    [Token(Token = "0x600003E")]
    [Address(RVA = "0x5961C30", Offset = "0x5960630", VA = "0x185961C30")]
    public static Shader Find(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003E token=0x600003E RVA=0x5961C30");
    }
}
