// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002A5")]
public class NavGraphContainer : MonoBehaviour
{
    [Token(Token = "0x20002A6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass45_0
    {
        [Token(Token = "0x4000D88")]
        [FieldOffset(Offset = "0x10")]
        public NavGraphEditorPoint from;

        [Token(Token = "0x4000D89")]
        [FieldOffset(Offset = "0x18")]
        public NavGraphEditorPoint to;

        [Token(Token = "0x6000F8B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass45_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F8B token=0x6000F8B RVA=0x6C2000");
        }

        [Token(Token = "0x6000F8C")]
        [Address(RVA = "0x22D59B0", Offset = "0x22D43B0", VA = "0x1822D59B0")]
        internal bool _003CHaveSamePath_003Eb__0(NavGraphEditorPath x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F8C token=0x6000F8C RVA=0x22D59B0");
        }
    }

    [Token(Token = "0x4000D71")]
    [FieldOffset(Offset = "0x20")]
    public List<NavMeshDoorLink> DoorLinks;

    [Token(Token = "0x4000D72")]
    [FieldOffset(Offset = "0x28")]
    public List<NavGraphEditorPoint> Points;

    [Token(Token = "0x4000D73")]
    [FieldOffset(Offset = "0x30")]
    public List<NavGraphEditorPath> Path;

    [Token(Token = "0x4000D74")]
    [FieldOffset(Offset = "0x38")]
    public List<NavGraphEditorPointWay> PointWays;

    [Token(Token = "0x4000D75")]
    [FieldOffset(Offset = "0x40")]
    public List<NavGraphVoxel> VoxelsList;

    [NonSerialized]
    [Token(Token = "0x4000D76")]
    [FieldOffset(Offset = "0x48")]
    public Dictionary<int, NavGraphEditorPoint> DcPoints;

    [NonSerialized]
    [Token(Token = "0x4000D77")]
    [FieldOffset(Offset = "0x50")]
    public Dictionary<int, NavGraphEditorPath> DcPath;

    [NonSerialized]
    [Token(Token = "0x4000D78")]
    [FieldOffset(Offset = "0x58")]
    public Dictionary<int, NavGraphEditorPointWay> DcPointWays;

    [NonSerialized]
    [Token(Token = "0x4000D79")]
    [FieldOffset(Offset = "0x60")]
    public Dictionary<int, NavGraphVoxel> DcVoxeles;

    [NonSerialized]
    [Token(Token = "0x4000D7A")]
    [FieldOffset(Offset = "0x68")]
    public NavGraphVoxel[,,] VoxelesArray;

    [Token(Token = "0x4000D7B")]
    [FieldOffset(Offset = "0x70")]
    public int MaxX;

    [Token(Token = "0x4000D7C")]
    [FieldOffset(Offset = "0x74")]
    public int MaxY;

    [Token(Token = "0x4000D7D")]
    [FieldOffset(Offset = "0x78")]
    public int MaxZ;

    [Token(Token = "0x4000D7E")]
    [FieldOffset(Offset = "0x7C")]
    public bool _drawSelected;

    [Token(Token = "0x4000D7F")]
    [FieldOffset(Offset = "0x80")]
    public float DistDrawCover;

    [Token(Token = "0x4000D80")]
    [FieldOffset(Offset = "0x84")]
    public float DistDrawVoxeles;

    [Token(Token = "0x4000D81")]
    [FieldOffset(Offset = "0x88")]
    public bool DrawVoxeles;

    [NonSerialized]
    [Token(Token = "0x4000D82")]
    [FieldOffset(Offset = "0x89")]
    public bool IsInited;

    [NonSerialized]
    [Token(Token = "0x4000D83")]
    [FieldOffset(Offset = "0x8C")]
    private int _searchId;

    [Token(Token = "0x4000D84")]
    [FieldOffset(Offset = "0x90")]
    private Vector3 min;

    [Token(Token = "0x4000D85")]
    [FieldOffset(Offset = "0x9C")]
    private Vector3 max;

    [Token(Token = "0x4000D86")]
    [FieldOffset(Offset = "0xA8")]
    private int _nextId;

    [Token(Token = "0x4000D87")]
    [FieldOffset(Offset = "0xB0")]
    private NavGraphWayAstar _lastWayAstar;

    [Token(Token = "0x170003F4")]
    public Vector3 Min
    {
        [Token(Token = "0x6000F6C")]
        [Address(RVA = "0x1AB2430", Offset = "0x1AB0E30", VA = "0x181AB2430")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F6C token=0x6000F6C RVA=0x1AB2430"); }
    }

    [Token(Token = "0x170003F5")]
    public Vector3 Max
    {
        [Token(Token = "0x6000F6D")]
        [Address(RVA = "0x1E94910", Offset = "0x1E93310", VA = "0x181E94910")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F6D token=0x6000F6D RVA=0x1E94910"); }
    }

    [Token(Token = "0x6000F69")]
    [Address(RVA = "0x22CE840", Offset = "0x22CD240", VA = "0x1822CE840")]
    public static List<GroupPoint> CollectCovers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F69 token=0x6000F69 RVA=0x22CE840");
    }

    [Token(Token = "0x6000F6A")]
    [Address(RVA = "0x22CE9B0", Offset = "0x22CD3B0", VA = "0x1822CE9B0")]
    private static NavGraphEditorPoint GetClosestPointRecursion(Vector3 pos, NavGraphVoxel voxel, HashSet<NavGraphVoxel> used)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F6A token=0x6000F6A RVA=0x22CE9B0");
    }

    [Token(Token = "0x6000F6B")]
    [Address(RVA = "0x22CEB60", Offset = "0x22CD560", VA = "0x1822CEB60")]
    private static List<IPositionPoint> CollectPointForMinMax()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F6B token=0x6000F6B RVA=0x22CEB60");
    }

    [Token(Token = "0x6000F6E")]
    [Address(RVA = "0x22CEEC0", Offset = "0x22CD8C0", VA = "0x1822CEEC0")]
    public void InitEditor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F6E token=0x6000F6E RVA=0x22CEEC0");
    }

    [Token(Token = "0x6000F6F")]
    [Address(RVA = "0x22CF040", Offset = "0x22CDA40", VA = "0x1822CF040")]
    public NavGraphVoxel GetVoxelEditor(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F6F token=0x6000F6F RVA=0x22CF040");
    }

    [Token(Token = "0x6000F70")]
    [Address(RVA = "0x22CF5A0", Offset = "0x22CDFA0", VA = "0x1822CF5A0")]
    public NavGraphVoxel GetVoxelSafe(Vector3 pos, bool withLogs = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F70 token=0x6000F70 RVA=0x22CF5A0");
    }

    [Token(Token = "0x6000F71")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void ConvertDicToList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F71 token=0x6000F71 RVA=0x6C2000");
    }

    [Token(Token = "0x6000F72")]
    [Address(RVA = "0x22CFD20", Offset = "0x22CE720", VA = "0x1822CFD20")]
    public void ConvertListToDic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F72 token=0x6000F72 RVA=0x22CFD20");
    }

    [Token(Token = "0x6000F73")]
    [Address(RVA = "0x22D00F0", Offset = "0x22CEAF0", VA = "0x1822D00F0")]
    public NavGraphEditorPointWay GetWay(int navGraphEditorPointWay)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F73 token=0x6000F73 RVA=0x22D00F0");
    }

    [Token(Token = "0x6000F74")]
    [Address(RVA = "0x22D0150", Offset = "0x22CEB50", VA = "0x1822D0150")]
    public int GetNewId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F74 token=0x6000F74 RVA=0x22D0150");
    }

    [Token(Token = "0x6000F75")]
    [Address(RVA = "0x22D0160", Offset = "0x22CEB60", VA = "0x1822D0160")]
    public void ResetId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F75 token=0x6000F75 RVA=0x22D0160");
    }

    [Token(Token = "0x6000F76")]
    [Address(RVA = "0x22D0170", Offset = "0x22CEB70", VA = "0x1822D0170")]
    public void AddPath(NavGraphEditorPath navGraphEditorPath)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F76 token=0x6000F76 RVA=0x22D0170");
    }

    [Token(Token = "0x6000F77")]
    [Address(RVA = "0x22D0210", Offset = "0x22CEC10", VA = "0x1822D0210")]
    public void AddWay(NavGraphEditorPointWay p1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F77 token=0x6000F77 RVA=0x22D0210");
    }

    [Token(Token = "0x6000F78")]
    [Address(RVA = "0x22D0270", Offset = "0x22CEC70", VA = "0x1822D0270")]
    public void CheckData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F78 token=0x6000F78 RVA=0x22D0270");
    }

    [Token(Token = "0x6000F79")]
    [Address(RVA = "0x22D08A0", Offset = "0x22CF2A0", VA = "0x1822D08A0")]
    public void RefreshData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F79 token=0x6000F79 RVA=0x22D08A0");
    }

    [Token(Token = "0x6000F7A")]
    [Address(RVA = "0x22D2090", Offset = "0x22D0A90", VA = "0x1822D2090")]
    public void RemovePoint(NavGraphEditorPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F7A token=0x6000F7A RVA=0x22D2090");
    }

    [Token(Token = "0x6000F7B")]
    [Address(RVA = "0x22D27E0", Offset = "0x22D11E0", VA = "0x1822D27E0")]
    public void RefreshPointsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F7B token=0x6000F7B RVA=0x22D27E0");
    }

    [Token(Token = "0x6000F7C")]
    [Address(RVA = "0x722BD0", Offset = "0x7215D0", VA = "0x180722BD0")]
    public void SetLastWayAstar(NavGraphWayAstar wayStarCalc)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F7C token=0x6000F7C RVA=0x722BD0");
    }

    [Token(Token = "0x6000F7D")]
    [Address(RVA = "0x22D3240", Offset = "0x22D1C40", VA = "0x1822D3240")]
    public bool HaveSamePath(NavGraphEditorPoint from, NavGraphEditorPoint to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F7D token=0x6000F7D RVA=0x22D3240");
    }

    [Token(Token = "0x6000F7E")]
    [Address(RVA = "0x22D33E0", Offset = "0x22D1DE0", VA = "0x1822D33E0")]
    public NavGraphEditorPoint GetClosets(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F7E token=0x6000F7E RVA=0x22D33E0");
    }

    [Token(Token = "0x6000F7F")]
    [Address(RVA = "0x22D3660", Offset = "0x22D2060", VA = "0x1822D3660")]
    public int GetSearchIdInGame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F7F token=0x6000F7F RVA=0x22D3660");
    }

    [Token(Token = "0x6000F80")]
    [Address(RVA = "0x22D3670", Offset = "0x22D2070", VA = "0x1822D3670")]
    public NavGraphVoxel GetVoxelByIndex(int i, int j, int k)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F80 token=0x6000F80 RVA=0x22D3670");
    }

    [Token(Token = "0x6000F81")]
    private void InitMinMax<T>(List<T> points)
        where T : IPositionPoint
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F81 token=0x6000F81 RVA=unavailable");
    }

    [Token(Token = "0x6000F82")]
    [Address(RVA = "0x22D3710", Offset = "0x22D2110", VA = "0x1822D3710")]
    private void RestoreNeightbourhoods(Dictionary<int, NavGraphVoxel> dcVoxeles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F82 token=0x6000F82 RVA=0x22D3710");
    }

    [Token(Token = "0x6000F83")]
    [Address(RVA = "0x22D3B10", Offset = "0x22D2510", VA = "0x1822D3B10")]
    private void AddNeighbouhoods(int deltaX, int deltaY, int deltaZ)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F83 token=0x6000F83 RVA=0x22D3B10");
    }

    [Token(Token = "0x6000F84")]
    [Address(RVA = "0x22D3D10", Offset = "0x22D2710", VA = "0x1822D3D10")]
    private void CreateVoxeles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F84 token=0x6000F84 RVA=0x22D3D10");
    }

    [Token(Token = "0x6000F85")]
    [Address(RVA = "0x22D4460", Offset = "0x22D2E60", VA = "0x1822D4460")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F85 token=0x6000F85 RVA=0x22D4460");
    }

    [Token(Token = "0x6000F86")]
    [Address(RVA = "0x22D44B0", Offset = "0x22D2EB0", VA = "0x1822D44B0")]
    private void GizmosDrawGraph()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F86 token=0x6000F86 RVA=0x22D44B0");
    }

    [Token(Token = "0x6000F87")]
    [Address(RVA = "0x22D4E90", Offset = "0x22D3890", VA = "0x1822D4E90")]
    private void OnDrawGizmosSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F87 token=0x6000F87 RVA=0x22D4E90");
    }

    [Token(Token = "0x6000F88")]
    [Address(RVA = "0x22D4EB0", Offset = "0x22D38B0", VA = "0x1822D4EB0")]
    private void TryDrawVoxeles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F88 token=0x6000F88 RVA=0x22D4EB0");
    }

    [Token(Token = "0x6000F89")]
    [Address(RVA = "0x22D51F0", Offset = "0x22D3BF0", VA = "0x1822D51F0")]
    public static NavGraphContainer CreateOfFind()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F89 token=0x6000F89 RVA=0x22D51F0");
    }

    [Token(Token = "0x6000F8A")]
    [Address(RVA = "0x22D5490", Offset = "0x22D3E90", VA = "0x1822D5490")]
    public NavGraphContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F8A token=0x6000F8A RVA=0x22D5490");
    }
}
