// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000125")]
public class DebugCoverFindGraphSearchData : IDebugCoverSearchGraph
{
    [Token(Token = "0x40006E1")]
    [FieldOffset(Offset = "0x10")]
    public float TimeSetted;

    [Token(Token = "0x40006E2")]
    [FieldOffset(Offset = "0x18")]
    private readonly CoverSearchData _data;

    [Token(Token = "0x40006E3")]
    [FieldOffset(Offset = "0x20")]
    private int lastStep;

    [Token(Token = "0x40006E4")]
    [FieldOffset(Offset = "0x28")]
    private readonly NavGraphVoxelSimple _startVoxel;

    [Token(Token = "0x40006E5")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<GroupPointSearchData> _checked;

    [Token(Token = "0x40006E6")]
    [FieldOffset(Offset = "0x38")]
    private readonly List<List<GroupPointSearchData>> pointsAtSteps;

    [Token(Token = "0x40006E7")]
    [FieldOffset(Offset = "0x40")]
    private readonly bool _doLog;

    [Token(Token = "0x170001FE")]
    public List<GroupPointSearchData> Checked
    {
        [Token(Token = "0x6000784")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000784 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._checked;
        }
    }

    [Token(Token = "0x170001FF")]
    public Vector3 PositionStart
    {
        [Token(Token = "0x6000785")]
        [Address(RVA = "0x1B53DE0", Offset = "0x1B527E0", VA = "0x181B53DE0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000785 token=0x6000785 RVA=0x1B53DE0"); }
    }

    [Token(Token = "0x6000786")]
    [Address(RVA = "0x1B53E10", Offset = "0x1B52810", VA = "0x181B53E10")]
    public DebugCoverFindGraphSearchData(CoverSearchData data, NavGraphVoxelSimple voxel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000786 token=0x6000786 RVA=0x1B53E10");
    }

    [Token(Token = "0x6000787")]
    [Address(RVA = "0x1B540B0", Offset = "0x1B52AB0", VA = "0x181B540B0")]
    public void AddStep(GroupPointSearchData point, NetCalcSortedList<GroupPointSearchData> list)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000787 token=0x6000787 RVA=0x1B540B0");
    }

    [Token(Token = "0x6000788")]
    [Address(RVA = "0x1B543A0", Offset = "0x1B52DA0", VA = "0x181B543A0")]
    public void TryPrintLogs(CustomNavigationPoint result)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000788 token=0x6000788 RVA=0x1B543A0");
    }

    [Token(Token = "0x6000789")]
    [Address(RVA = "0x1B550B0", Offset = "0x1B53AB0", VA = "0x181B550B0")]
    public static Color GetColorByCause(ECoverCheckCause cause)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000789 token=0x6000789 RVA=0x1B550B0");
    }

    [Token(Token = "0x600078A")]
    [Address(RVA = "0x1B55150", Offset = "0x1B53B50", VA = "0x181B55150")]
    public void GizmosDrawBySteps(int debugLastCoverDrawSteps)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600078A token=0x600078A RVA=0x1B55150");
    }
}
