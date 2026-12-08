// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028AC")]
public class VaultingMovesModel : IVaulingMovesModel
{
    [Token(Token = "0x400E2AE")]
    [FieldOffset(Offset = "0x10")]
    private readonly IVaultingModel _model;

    [Token(Token = "0x400E2AF")]
    [FieldOffset(Offset = "0x18")]
    private readonly Transform _gridRoot;

    [Token(Token = "0x400E2B0")]
    [FieldOffset(Offset = "0x20")]
    private readonly IMovesSettings _movesSettings;

    [Token(Token = "0x400E2B1")]
    [FieldOffset(Offset = "0x28")]
    private readonly VaultMoveModel _climbOverState;

    [Token(Token = "0x400E2B2")]
    [FieldOffset(Offset = "0x30")]
    private readonly ClimbMoveModel _climbUpState;

    [Token(Token = "0x400E2B3")]
    [FieldOffset(Offset = "0x38")]
    private readonly float _minVaultingHeight;

    [Token(Token = "0x400E2B4")]
    [FieldOffset(Offset = "0x3C")]
    private readonly float _maxVaultingHeight;

    [Token(Token = "0x400E2B5")]
    [FieldOffset(Offset = "0x40")]
    private readonly float _minVaultingLength;

    [Token(Token = "0x400E2B6")]
    [FieldOffset(Offset = "0x44")]
    private readonly float _maxVaultingLength;

    [Token(Token = "0x17002664")]
    public float MinVaultingHeight
    {
        [Token(Token = "0x600FF92")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600FF92 nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._minVaultingHeight;
        }
    }

    [Token(Token = "0x17002665")]
    public float MaxVaultingHeight
    {
        [Token(Token = "0x600FF93")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20", Slot = "5")]
        get
        {
            // Reimplemented token=0x0600FF93 nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxVaultingHeight;
        }
    }

    [Token(Token = "0x17002666")]
    public float MinVaultingLength
    {
        [Token(Token = "0x600FF94")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600FF94 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._minVaultingLength;
        }
    }

    [Token(Token = "0x17002667")]
    public float MaxVaultingLength
    {
        [Token(Token = "0x600FF95")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0", Slot = "7")]
        get
        {
            // Reimplemented token=0x0600FF95 nativeRVA=0xE16DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._maxVaultingLength;
        }
    }

    [Token(Token = "0x17002668")]
    public IVaultingMove VaultState
    {
        [Token(Token = "0x600FF96")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF96 token=0x600FF96 RVA=0x7246A0"); }
    }

    [Token(Token = "0x17002669")]
    public IVaultingMove ClimbState
    {
        [Token(Token = "0x600FF97")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF97 token=0x600FF97 RVA=0x78C440"); }
    }

    [Token(Token = "0x600FF91")]
    [Address(RVA = "0xEBD000", Offset = "0xEBBA00", VA = "0x180EBD000")]
    public VaultingMovesModel(IVaultingModel model, Transform gridRoot, IVaultingSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF91 token=0x600FF91 RVA=0xEBD000");
    }
}
