// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InputSystem;

[Token(Token = "0x200234E")]
public class RemoteAxisUpdater : IInputUpdater
{
    [Token(Token = "0x200234F")]
    public struct POINT
    {
        [Token(Token = "0x400CAB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int X;

        [Token(Token = "0x400CAB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x4")]
        public int Y;

        [Token(Token = "0x600E158")]
        [Address(RVA = "0x6C2020", Offset = "0x6C0A20", VA = "0x1806C2020")]
        public POINT(int x, int y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E158 token=0x600E158 RVA=0x6C2020");
        }
    }

    [Token(Token = "0x2002350")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400CAB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Action _003C0_003E__CursorLockModeChangedHandler;
    }

    [Token(Token = "0x400CAAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<int, RemoteAxisUpdater> _pool;

    [Token(Token = "0x400CAB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static CursorLockMode _currentLockMode;

    [Token(Token = "0x400CAB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC")]
    private static CursorLockMode _actualLockMode;

    [Token(Token = "0x400CAB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly int _axisIndex;

    [Token(Token = "0x400CAB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
    private float _lastValue;

    [Token(Token = "0x400CAB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private float _currentValue;

    [PreserveSig]
    [Token(Token = "0x600E14F")]
    [Address(RVA = "0xC7C4A0", Offset = "0xC7AEA0", VA = "0x180C7C4A0")]
    private static extern bool SetCursorPos(int X, int Y);

    [PreserveSig]
    [Token(Token = "0x600E150")]
    [Address(RVA = "0xC7C530", Offset = "0xC7AF30", VA = "0x180C7C530")]
    private static extern bool GetCursorPos(out POINT pos);

    [Token(Token = "0x600E151")]
    [Address(RVA = "0xC7C5B0", Offset = "0xC7AFB0", VA = "0x180C7C5B0")]
    public static RemoteAxisUpdater GetUpdater(int axisIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E151 token=0x600E151 RVA=0xC7C5B0");
    }

    [Token(Token = "0x600E152")]
    [Address(RVA = "0xC7C6F0", Offset = "0xC7B0F0", VA = "0x180C7C6F0", Slot = "5")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E152 token=0x600E152 RVA=0xC7C6F0");
    }

    [Token(Token = "0x600E153")]
    [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "4")]
    public float GetValue()
    {
        // Reimplemented token=0x0600E153 nativeRVA=0x8B9A90.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._currentValue;
    }

    [Token(Token = "0x600E154")]
    [Address(RVA = "0xC7CB50", Offset = "0xC7B550", VA = "0x180C7CB50")]
    private void CorrectCursorPosition(float deltaValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E154 token=0x600E154 RVA=0xC7CB50");
    }

    [Token(Token = "0x600E155")]
    [Address(RVA = "0xC7CD60", Offset = "0xC7B760", VA = "0x180C7CD60")]
    private static void CursorLockModeChangedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E155 token=0x600E155 RVA=0xC7CD60");
    }

    [Token(Token = "0x600E156")]
    [Address(RVA = "0xC7CE10", Offset = "0xC7B810", VA = "0x180C7CE10")]
    private RemoteAxisUpdater(int axisIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E156 token=0x600E156 RVA=0xC7CE10");
    }

    [Token(Token = "0x600E157")]
    [Address(RVA = "0xC7D030", Offset = "0xC7BA30", VA = "0x180C7D030")]
    static RemoteAxisUpdater()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E157 token=0x600E157 RVA=0xC7D030");
    }
}
