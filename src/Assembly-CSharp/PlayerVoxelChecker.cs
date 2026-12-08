// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20005EA")]
public class PlayerVoxelChecker : IVoxelChecker
{
    [Token(Token = "0x4002043")]
    public const float COEF = 100f;

    [Token(Token = "0x4002044")]
    [FieldOffset(Offset = "0x10")]
    private List<NavGraphEditorPathValue> _changedPath;

    [Token(Token = "0x4002045")]
    [FieldOffset(Offset = "0x18")]
    private NavMeshDoorLink[] _affectedDoorLinks;

    [Token(Token = "0x4002046")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private NavGraphVoxel Voxel__BackingField;

    [Token(Token = "0x17000742")]
    public NavGraphVoxel Voxel
    {
        [Token(Token = "0x6002CB3")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06002CB3 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Voxel__BackingField;
        }
        [Token(Token = "0x6002CB4")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CB4 token=0x6002CB4 RVA=0x710A20"); }
    }

    [Token(Token = "0x6002CB5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public void SetPos(Vector3 pos, bool withLogs = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CB5 token=0x6002CB5 RVA=0x6C2000");
    }

    [Token(Token = "0x6002CB6")]
    [Address(RVA = "0x1B7B4E0", Offset = "0x1B79EE0", VA = "0x181B7B4E0")]
    public int AffectedElements()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CB6 token=0x6002CB6 RVA=0x1B7B4E0");
    }

    [Token(Token = "0x6002CB7")]
    [Address(RVA = "0x1B7B530", Offset = "0x1B79F30", VA = "0x181B7B530")]
    public int AffectedDoorElements()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CB7 token=0x6002CB7 RVA=0x1B7B530");
    }

    [Token(Token = "0x6002CB8")]
    [Address(RVA = "0x1B7B550", Offset = "0x1B79F50", VA = "0x181B7B550")]
    public Vector3 GetVoxelPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CB8 token=0x6002CB8 RVA=0x1B7B550");
    }

    [Token(Token = "0x6002CB9")]
    [Address(RVA = "0x1B7B580", Offset = "0x1B79F80", VA = "0x181B7B580", Slot = "5")]
    public void TryDrawAffectionGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CB9 token=0x6002CB9 RVA=0x1B7B580");
    }

    [Token(Token = "0x6002CBA")]
    [Address(RVA = "0x1B7B950", Offset = "0x1B7A350", VA = "0x181B7B950")]
    private void DropCoefIfPossible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CBA token=0x6002CBA RVA=0x1B7B950");
    }

    [Token(Token = "0x6002CBB")]
    [Address(RVA = "0x1B7BB70", Offset = "0x1B7A570", VA = "0x181B7BB70", Slot = "6")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CBB token=0x6002CBB RVA=0x1B7BB70");
    }

    [Token(Token = "0x6002CBC")]
    [Address(RVA = "0x1B7BB80", Offset = "0x1B7A580", VA = "0x181B7BB80")]
    public PlayerVoxelChecker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002CBC token=0x6002CBC RVA=0x1B7BB80");
    }
}
