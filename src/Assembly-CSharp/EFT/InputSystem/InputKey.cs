// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.InputSystem;

[Token(Token = "0x2002328")]
public sealed class InputKey : IGameKey, IInputUpdater
{
    [Token(Token = "0x400CA50")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<KeyCode, InputKey> _pool;

    [Token(Token = "0x400CA51")]
    [FieldOffset(Offset = "0x10")]
    public readonly KeyCode Key;

    [Token(Token = "0x400CA52")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private InputCombination InUseBy__BackingField;

    [Token(Token = "0x400CA53")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool ReleaseNextFrame__BackingField;

    [Token(Token = "0x400CA54")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private EKeyPress Press__BackingField;

    [Token(Token = "0x17002000")]
    public bool IsAxis
    {
        [Token(Token = "0x600E0A8")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E0A8 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17002001")]
    public InputCombination InUseBy
    {
        [Token(Token = "0x600E0A9")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E0A9 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InUseBy__BackingField;
        }
        [Token(Token = "0x600E0AA")]
        [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30", Slot = "9")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0AA token=0x600E0AA RVA=0x759C30"); }
    }

    [Token(Token = "0x17002002")]
    public bool ReleaseNextFrame
    {
        [Token(Token = "0x600E0AB")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E0AB nativeRVA=0x6C3750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReleaseNextFrame__BackingField;
        }
        [Token(Token = "0x600E0AC")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600E0AC nativeRVA=0x6C3760.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ReleaseNextFrame__BackingField = value;
        }
    }

    [Token(Token = "0x17002003")]
    public EKeyPress Press
    {
        [Token(Token = "0x600E0AD")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E0AD nativeRVA=0x70EAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Press__BackingField;
        }
        [Token(Token = "0x600E0AE")]
        [Address(RVA = "0x871A40", Offset = "0x870440", VA = "0x180871A40", Slot = "11")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600E0AE nativeRVA=0x871A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Press__BackingField = value;
        }
    }

    [Token(Token = "0x600E0A7")]
    [Address(RVA = "0xC6DF80", Offset = "0xC6C980", VA = "0x180C6DF80")]
    public static InputKey GetKey(KeyCode key, bool ignorePool = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0A7 token=0x600E0A7 RVA=0xC6DF80");
    }

    [Token(Token = "0x600E0AF")]
    [Address(RVA = "0xC6E0D0", Offset = "0xC6CAD0", VA = "0x180C6E0D0", Slot = "13")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0AF token=0x600E0AF RVA=0xC6E0D0");
    }

    [Token(Token = "0x600E0B0")]
    [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0B0 token=0x600E0B0 RVA=0x804E20");
    }

    [Token(Token = "0x600E0B1")]
    [Address(RVA = "0xC6E1C0", Offset = "0xC6CBC0", VA = "0x180C6E1C0", Slot = "12")]
    public float GetValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0B1 token=0x600E0B1 RVA=0xC6E1C0");
    }

    [Token(Token = "0x600E0B2")]
    [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
    private InputKey(KeyCode key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0B2 token=0x600E0B2 RVA=0x6C2010");
    }

    [Token(Token = "0x600E0B3")]
    [Address(RVA = "0xC6E1F0", Offset = "0xC6CBF0", VA = "0x180C6E1F0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0B3 token=0x600E0B3 RVA=0xC6E1F0");
    }

    [Token(Token = "0x600E0B4")]
    [Address(RVA = "0xC6E2C0", Offset = "0xC6CCC0", VA = "0x180C6E2C0")]
    static InputKey()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E0B4 token=0x600E0B4 RVA=0xC6E2C0");
    }
}
