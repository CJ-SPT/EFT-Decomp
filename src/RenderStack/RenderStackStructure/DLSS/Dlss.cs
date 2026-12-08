// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.DLSS;

[Token(Token = "0x200038D")]
public static class Dlss
{
    [Token(Token = "0x4001806")]
    private const int MaxInitializeAttempts = 3;

    [Token(Token = "0x4001807")]
    [FieldOffset(Offset = "0x0")]
    private static bool _isSupported;

    [Token(Token = "0x4001808")]
    [FieldOffset(Offset = "0x4")]
    private static int _initializeAttempts;

    [Token(Token = "0x4001809")]
    [FieldOffset(Offset = "0x8")]
    private static int _activeUpscalers;

    [Token(Token = "0x170008DC")]
    public static bool IsInitialized
    {
        [Token(Token = "0x60017F6")]
        [Address(RVA = "0x12C6790", Offset = "0x12C5190", VA = "0x1812C6790")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017F6 token=0x60017F6 RVA=0x12C6790"); }
    }

    [Token(Token = "0x60017F7")]
    [Address(RVA = "0x4A6F1E0", Offset = "0x4A6DBE0", VA = "0x184A6F1E0")]
    public static bool IsSupported()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017F7 token=0x60017F7 RVA=0x4A6F1E0");
    }

    [Token(Token = "0x60017F8")]
    [Address(RVA = "0x4A6F2C0", Offset = "0x4A6DCC0", VA = "0x184A6F2C0")]
    public static void ApplyPreset(EDLSSPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017F8 token=0x60017F8 RVA=0x4A6F2C0");
    }

    [Token(Token = "0x60017F9")]
    [Address(RVA = "0x4A6F340", Offset = "0x4A6DD40", VA = "0x184A6F340")]
    internal static void Acquire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017F9 token=0x60017F9 RVA=0x4A6F340");
    }

    [Token(Token = "0x60017FA")]
    [Address(RVA = "0x4A6F380", Offset = "0x4A6DD80", VA = "0x184A6F380")]
    internal static void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017FA token=0x60017FA RVA=0x4A6F380");
    }

    [Token(Token = "0x60017FB")]
    [Address(RVA = "0x4A6F3C0", Offset = "0x4A6DDC0", VA = "0x184A6F3C0")]
    internal static Vector2Int GetRenderSize(Vector2Int outputSize, Quality quality)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017FB token=0x60017FB RVA=0x4A6F3C0");
    }
}
