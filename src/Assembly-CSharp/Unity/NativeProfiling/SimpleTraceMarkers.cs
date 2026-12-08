// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine.LowLevel;

namespace Unity.NativeProfiling;

[Token(Token = "0x200154B")]
public static class SimpleTraceMarkers
{
    [Token(Token = "0x200154C")]
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate uint PlayerLoopDelegate();

    [Token(Token = "0x200154D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x40081B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int level;

        [Token(Token = "0x40081B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Type type;

        [Token(Token = "0x40081B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PlayerLoopDelegate systemDelegate;

        [Token(Token = "0x6008A08")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A08 token=0x6008A08 RVA=0x6C2000");
        }

        [Token(Token = "0x6008A09")]
        [Address(RVA = "0x2412CC0", Offset = "0x24116C0", VA = "0x182412CC0")]
        internal void _003CPatchSystem_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A09 token=0x6008A09 RVA=0x2412CC0");
        }
    }

    [Token(Token = "0x40081B5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static int m_LastLevel;

    [Token(Token = "0x40081B6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static SimpleProfiler _simpleProfiler;

    [Token(Token = "0x6008A00")]
    [Address(RVA = "0x24122C0", Offset = "0x2410CC0", VA = "0x1824122C0")]
    [Conditional("DEVELOPMENT_BUILD")]
    private static void Integrate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A00 token=0x6008A00 RVA=0x24122C0");
    }

    [Token(Token = "0x6008A01")]
    [Address(RVA = "0x2412430", Offset = "0x2410E30", VA = "0x182412430")]
    private static void TraceMarker(int level, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A01 token=0x6008A01 RVA=0x2412430");
    }

    [Token(Token = "0x6008A02")]
    [Address(RVA = "0x24125A0", Offset = "0x2410FA0", VA = "0x1824125A0")]
    private static PlayerLoopSystem PatchSystem(PlayerLoopSystem system, int level, IntPtr nullFnc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A02 token=0x6008A02 RVA=0x24125A0");
    }

    [Token(Token = "0x6008A03")]
    [Address(RVA = "0x2412BE0", Offset = "0x24115E0", VA = "0x182412BE0")]
    static SimpleTraceMarkers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008A03 token=0x6008A03 RVA=0x2412BE0");
    }
}
