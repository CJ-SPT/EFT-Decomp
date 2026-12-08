// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InputSystem;

[Token(Token = "0x2002311")]
public class AxisUpdater : IInputUpdater
{
    [Token(Token = "0x400C8EF")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<string, AxisUpdater> _pool;

    [Token(Token = "0x400C8F0")]
    [FieldOffset(Offset = "0x10")]
    private readonly string _axisName;

    [Token(Token = "0x400C8F1")]
    [FieldOffset(Offset = "0x18")]
    private float _currentValue;

    [Token(Token = "0x600E053")]
    [Address(RVA = "0xC6A720", Offset = "0xC69120", VA = "0x180C6A720")]
    public static AxisUpdater GetUpdater(string axisName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E053 token=0x600E053 RVA=0xC6A720");
    }

    [Token(Token = "0x600E054")]
    [Address(RVA = "0xC6A8A0", Offset = "0xC692A0", VA = "0x180C6A8A0", Slot = "5")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E054 token=0x600E054 RVA=0xC6A8A0");
    }

    [Token(Token = "0x600E055")]
    [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90", Slot = "4")]
    public float GetValue()
    {
        // Reimplemented token=0x0600E055 nativeRVA=0x8B9A90.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._currentValue;
    }

    [Token(Token = "0x600E056")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    private AxisUpdater(string axisName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E056 token=0x600E056 RVA=0x700780");
    }

    [Token(Token = "0x600E057")]
    [Address(RVA = "0xC6A8C0", Offset = "0xC692C0", VA = "0x180C6A8C0")]
    static AxisUpdater()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E057 token=0x600E057 RVA=0xC6A8C0");
    }
}
