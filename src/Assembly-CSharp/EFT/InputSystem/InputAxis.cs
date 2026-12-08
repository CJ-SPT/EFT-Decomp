// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.InputSystem;

[Token(Token = "0x200231C")]
public sealed class InputAxis : IGameKey, IInputUpdater
{
    [Token(Token = "0x400CA2D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<string, InputAxis> _axisPool;

    [Token(Token = "0x400CA2E")]
    [FieldOffset(Offset = "0x10")]
    private readonly string _axisName;

    [Token(Token = "0x400CA2F")]
    [FieldOffset(Offset = "0x18")]
    private readonly float _deadZone;

    [Token(Token = "0x400CA30")]
    [FieldOffset(Offset = "0x1C")]
    private readonly float _sensitivity;

    [Token(Token = "0x400CA31")]
    [FieldOffset(Offset = "0x20")]
    private readonly float _sign;

    [Token(Token = "0x400CA32")]
    [FieldOffset(Offset = "0x28")]
    private IInputUpdater _gameAxis;

    [Token(Token = "0x400CA33")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private InputCombination InUseBy__BackingField;

    [Token(Token = "0x400CA34")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private bool ReleaseNextFrame__BackingField;

    [Token(Token = "0x400CA35")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private EKeyPress Press__BackingField;

    [Token(Token = "0x17001FF6")]
    public bool IsAxis
    {
        [Token(Token = "0x600E06D")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600E06D nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17001FF7")]
    public InputCombination InUseBy
    {
        [Token(Token = "0x600E06E")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "8")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E06E nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.InUseBy__BackingField;
        }
        [Token(Token = "0x600E06F")]
        [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0", Slot = "9")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E06F token=0x600E06F RVA=0x7D5EE0"); }
    }

    [Token(Token = "0x17001FF8")]
    public bool ReleaseNextFrame
    {
        [Token(Token = "0x600E070")]
        [Address(RVA = "0x73CB70", Offset = "0x73B570", VA = "0x18073CB70", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E070 nativeRVA=0x73CB70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ReleaseNextFrame__BackingField;
        }
        [Token(Token = "0x600E071")]
        [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600E071 nativeRVA=0x73CB80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ReleaseNextFrame__BackingField = value;
        }
    }

    [Token(Token = "0x17001FF9")]
    public EKeyPress Press
    {
        [Token(Token = "0x600E072")]
        [Address(RVA = "0x871A80", Offset = "0x870480", VA = "0x180871A80", Slot = "10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E072 nativeRVA=0x871A80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Press__BackingField;
        }
        [Token(Token = "0x600E073")]
        [Address(RVA = "0x871A90", Offset = "0x870490", VA = "0x180871A90", Slot = "11")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600E073 nativeRVA=0x871A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Press__BackingField = value;
        }
    }

    [Token(Token = "0x600E06C")]
    [Address(RVA = "0xC6B960", Offset = "0xC6A360", VA = "0x180C6B960")]
    public static InputAxis GetAxis(string axisName, bool positiveAxis, float deadZone, float sensitivity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E06C token=0x600E06C RVA=0xC6B960");
    }

    [Token(Token = "0x600E074")]
    [Address(RVA = "0xC6BC30", Offset = "0xC6A630", VA = "0x180C6BC30", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E074 token=0x600E074 RVA=0xC6BC30");
    }

    [Token(Token = "0x600E075")]
    [Address(RVA = "0xC6BCA0", Offset = "0xC6A6A0", VA = "0x180C6BCA0", Slot = "13")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E075 token=0x600E075 RVA=0xC6BCA0");
    }

    [Token(Token = "0x600E076")]
    [Address(RVA = "0xC6BD70", Offset = "0xC6A770", VA = "0x180C6BD70", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E076 token=0x600E076 RVA=0xC6BD70");
    }

    [Token(Token = "0x600E077")]
    [Address(RVA = "0xC6BDC0", Offset = "0xC6A7C0", VA = "0x180C6BDC0", Slot = "12")]
    public float GetValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E077 token=0x600E077 RVA=0xC6BDC0");
    }

    [Token(Token = "0x600E078")]
    [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
    public IInputUpdater GetActualAxis()
    {
        // Reimplemented token=0x0600E078 nativeRVA=0x7246A0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._gameAxis;
    }

    [Token(Token = "0x600E079")]
    [Address(RVA = "0xC6BEE0", Offset = "0xC6A8E0", VA = "0x180C6BEE0")]
    private void RenewUpdater(string axisName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E079 token=0x600E079 RVA=0xC6BEE0");
    }

    [Token(Token = "0x600E07A")]
    [Address(RVA = "0xC6BF90", Offset = "0xC6A990", VA = "0x180C6BF90")]
    private InputAxis(string axisName, float sign, float deadZone, float sensitivity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E07A token=0x600E07A RVA=0xC6BF90");
    }

    [Token(Token = "0x600E07B")]
    [Address(RVA = "0xC6C000", Offset = "0xC6AA00", VA = "0x180C6C000")]
    static InputAxis()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E07B token=0x600E07B RVA=0xC6C000");
    }
}
