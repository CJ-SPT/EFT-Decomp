// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vaulting.Models;

[Token(Token = "0x20028A1")]
public class GridPointsModel : IGridPointsModel, IGridPointsModelDebug
{
    [Token(Token = "0x400E28C")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _gridRoot;

    [Token(Token = "0x400E28D")]
    [FieldOffset(Offset = "0x18")]
    private readonly int _layersToIgonre;

    [Token(Token = "0x400E28E")]
    [FieldOffset(Offset = "0x20")]
    private List<Vector3> _frontFromLocalPositions;

    [Token(Token = "0x400E28F")]
    [FieldOffset(Offset = "0x28")]
    private List<Vector3> _frontToLocalPositions;

    [Token(Token = "0x400E290")]
    [FieldOffset(Offset = "0x30")]
    private List<Vector3> _topFromLocalPositions;

    [Token(Token = "0x400E291")]
    [FieldOffset(Offset = "0x38")]
    private List<Vector3> _frontFromWorldPositions;

    [Token(Token = "0x400E292")]
    [FieldOffset(Offset = "0x40")]
    private List<Vector3> _frontToWorldPositions;

    [Token(Token = "0x400E293")]
    [FieldOffset(Offset = "0x48")]
    private List<Vector3> _topFromWorldPositions;

    [Token(Token = "0x400E294")]
    [FieldOffset(Offset = "0x50")]
    private List<VaultingPoint> _forwardLocalHitPoints;

    [Token(Token = "0x400E295")]
    [FieldOffset(Offset = "0x58")]
    private List<VaultingPoint> _verticalLocalHitPoints;

    [Token(Token = "0x400E296")]
    [FieldOffset(Offset = "0x60")]
    private List<VaultingPoint> _allLocalHitPoints;

    [Token(Token = "0x400E297")]
    [FieldOffset(Offset = "0x68")]
    private List<VaultingPoint> _forwardWorldHitPoints;

    [Token(Token = "0x400E298")]
    [FieldOffset(Offset = "0x70")]
    private List<VaultingPoint> _verticalWorldHitPoints;

    [Token(Token = "0x400E299")]
    [FieldOffset(Offset = "0x78")]
    private List<VaultingPoint> _allWorldHitPoints;

    [Token(Token = "0x17002642")]
    public Vector3 GridRootPosition
    {
        [Token(Token = "0x600FF48")]
        [Address(RVA = "0xEB9C10", Offset = "0xEB8610", VA = "0x180EB9C10", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF48 token=0x600FF48 RVA=0xEB9C10"); }
    }

    [Token(Token = "0x17002643")]
    public List<Vector3> FrontFromPositions
    {
        [Token(Token = "0x600FF49")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "10")]
        get
        {
            // Reimplemented token=0x0600FF49 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._frontFromLocalPositions;
        }
    }

    [Token(Token = "0x17002644")]
    public List<Vector3> TopFromPositions
    {
        [Token(Token = "0x600FF4A")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "11")]
        get
        {
            // Reimplemented token=0x0600FF4A nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._topFromLocalPositions;
        }
    }

    [Token(Token = "0x17002645")]
    public List<VaultingPoint> ForwardWorldHitPoints
    {
        [Token(Token = "0x600FF4B")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600FF4B nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._forwardWorldHitPoints;
        }
    }

    [Token(Token = "0x17002646")]
    public List<VaultingPoint> VerticalWorldHitPoints
    {
        [Token(Token = "0x600FF4C")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "5")]
        get
        {
            // Reimplemented token=0x0600FF4C nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._verticalWorldHitPoints;
        }
    }

    [Token(Token = "0x17002647")]
    public List<VaultingPoint> AllWorldHitPoints
    {
        [Token(Token = "0x600FF4D")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600FF4D nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._allWorldHitPoints;
        }
    }

    [Token(Token = "0x600FF4E")]
    [Address(RVA = "0xEB9CE0", Offset = "0xEB86E0", VA = "0x180EB9CE0")]
    public GridPointsModel(Transform gridRoot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF4E token=0x600FF4E RVA=0xEB9CE0");
    }

    [Token(Token = "0x600FF4F")]
    [Address(RVA = "0xEB9E20", Offset = "0xEB8820", VA = "0x180EB9E20")]
    private void Initialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF4F token=0x600FF4F RVA=0xEB9E20");
    }

    [Token(Token = "0x600FF50")]
    [Address(RVA = "0xEBA290", Offset = "0xEB8C90", VA = "0x180EBA290", Slot = "7")]
    public void RecalculateGrid(IGridSettingsDataTransferModel data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF50 token=0x600FF50 RVA=0xEBA290");
    }

    [Token(Token = "0x600FF51")]
    [Address(RVA = "0xEBA2D0", Offset = "0xEB8CD0", VA = "0x180EBA2D0")]
    private void CalculateFrontGridPoints(ref IGridSettingsDataTransferModel data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF51 token=0x600FF51 RVA=0xEBA2D0");
    }

    [Token(Token = "0x600FF52")]
    [Address(RVA = "0xEBA6C0", Offset = "0xEB90C0", VA = "0x180EBA6C0")]
    private void CalculateTopGridPoints(ref IGridSettingsDataTransferModel data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF52 token=0x600FF52 RVA=0xEBA6C0");
    }

    [Token(Token = "0x600FF53")]
    [Address(RVA = "0xEBA9E0", Offset = "0xEB93E0", VA = "0x180EBA9E0", Slot = "8")]
    public void CalculateHitPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF53 token=0x600FF53 RVA=0xEBA9E0");
    }

    [Token(Token = "0x600FF54")]
    [Address(RVA = "0xEBAA10", Offset = "0xEB9410", VA = "0x180EBAA10")]
    private void CalculateForwardHitPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF54 token=0x600FF54 RVA=0xEBAA10");
    }

    [Token(Token = "0x600FF55")]
    [Address(RVA = "0xEBB1B0", Offset = "0xEB9BB0", VA = "0x180EBB1B0")]
    private void CalculateVerticalHitPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF55 token=0x600FF55 RVA=0xEBB1B0");
    }

    [Token(Token = "0x600FF56")]
    [Address(RVA = "0xEBB7E0", Offset = "0xEBA1E0", VA = "0x180EBB7E0")]
    private bool HasForwardPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF56 token=0x600FF56 RVA=0xEBB7E0");
    }

    [Token(Token = "0x600FF57")]
    [Address(RVA = "0xEBB840", Offset = "0xEBA240", VA = "0x180EBB840")]
    private bool HasTopPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF57 token=0x600FF57 RVA=0xEBB840");
    }

    [Token(Token = "0x600FF58")]
    [Address(RVA = "0xEBB890", Offset = "0xEBA290", VA = "0x180EBB890")]
    private void ClearPositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF58 token=0x600FF58 RVA=0xEBB890");
    }

    [Token(Token = "0x600FF59")]
    [Address(RVA = "0xEBB930", Offset = "0xEBA330", VA = "0x180EBB930")]
    private void ClearHitPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF59 token=0x600FF59 RVA=0xEBB930");
    }

    [Token(Token = "0x600FF5A")]
    [Address(RVA = "0xEBBA30", Offset = "0xEBA430", VA = "0x180EBBA30")]
    private void ClearAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FF5A token=0x600FF5A RVA=0xEBBA30");
    }
}
