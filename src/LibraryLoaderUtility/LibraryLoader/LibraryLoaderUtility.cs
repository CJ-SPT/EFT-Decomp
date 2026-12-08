// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace LibraryLoader;

[Token(Token = "0x2000007")]
public sealed class LibraryLoaderUtility
{
    [Token(Token = "0x4000008")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly ILogHandler _logger;

    [PreserveSig]
    [Token(Token = "0x6000009")]
    [Address(RVA = "0x4443FF0", Offset = "0x44429F0", VA = "0x184443FF0")]
    private static extern IntPtr LoadLibraryW(string path);

    [PreserveSig]
    [Token(Token = "0x600000A")]
    [Address(RVA = "0x4444090", Offset = "0x4442A90", VA = "0x184444090")]
    private static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

    [PreserveSig]
    [Token(Token = "0x600000B")]
    [Address(RVA = "0x4444150", Offset = "0x4442B50", VA = "0x184444150")]
    private static extern int FreeLibrary(IntPtr hModule);

    [Token(Token = "0x600000C")]
    [Address(RVA = "0x44441E0", Offset = "0x4442BE0", VA = "0x1844441E0")]
    public LibraryLoaderUtility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x44441E0");
    }

    [Token(Token = "0x600000D")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public LibraryLoaderUtility(ILogHandler logger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x700780");
    }

    [Token(Token = "0x600000E")]
    [Address(RVA = "0x44442C0", Offset = "0x4442CC0", VA = "0x1844442C0")]
    public LoadDllResult LoadDll(string path)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x44442C0");
    }

    [Token(Token = "0x600000F")]
    [Address(RVA = "0x4444650", Offset = "0x4443050", VA = "0x184444650")]
    public int ReleaseDll(IntPtr dllPtr)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x4444650");
    }

    [Token(Token = "0x6000010")]
    public GetFuncResult<TDelegate> GetFunction<TDelegate>(IntPtr dllPtr, string functionName)
        where TDelegate : class
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=unavailable");
    }

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x44449E0", Offset = "0x44433E0", VA = "0x1844449E0")]
    private LoadFuncResult InternalGetProcAddress(IntPtr dllPtr, string procName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x44449E0");
    }
}
