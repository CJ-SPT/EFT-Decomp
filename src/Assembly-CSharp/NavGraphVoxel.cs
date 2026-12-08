// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20002AC")]
public class NavGraphVoxel : NavGraphVoxelBase
{
    [NonSerialized]
    [Token(Token = "0x4000DB1")]
    [FieldOffset(Offset = "0x28")]
    public List<NavGraphEditorPoint> Points;

    [NonSerialized]
    [Token(Token = "0x4000DB2")]
    [FieldOffset(Offset = "0x30")]
    public List<NavGraphEditorPathValue> Pathes;

    [NonSerialized]
    [Token(Token = "0x4000DB3")]
    [FieldOffset(Offset = "0x38")]
    public List<NavGraphVoxel> Neightbourhoods;

    [Token(Token = "0x4000DB4")]
    [FieldOffset(Offset = "0x40")]
    public NavMeshDoorLink[] DoorLinks;

    [Token(Token = "0x4000DB5")]
    [FieldOffset(Offset = "0x48")]
    public NavMeshDoorLink[] DoorLinksAffected;

    [Token(Token = "0x4000DB6")]
    [FieldOffset(Offset = "0x50")]
    public List<int> PointsIds;

    [Token(Token = "0x4000DB7")]
    [FieldOffset(Offset = "0x58")]
    public List<int> NeightbourhoodsIds;

    [Token(Token = "0x6000FBE")]
    [Address(RVA = "0x22D81E0", Offset = "0x22D6BE0", VA = "0x1822D81E0")]
    public NavGraphVoxel(Vector3 pos, int indexX, int indexY, int indexZ, int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FBE token=0x6000FBE RVA=0x22D81E0");
    }

    [Token(Token = "0x6000FBF")]
    [Address(RVA = "0x22D8520", Offset = "0x22D6F20", VA = "0x1822D8520")]
    public void AddPoint(NavGraphEditorPoint newPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FBF token=0x6000FBF RVA=0x22D8520");
    }

    [Token(Token = "0x6000FC0")]
    [Address(RVA = "0x22D85F0", Offset = "0x22D6FF0", VA = "0x1822D85F0")]
    public NavGraphEditorPoint GetClosestPoint(Vector3 crn, out float sDist, int excuedPoint = -1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC0 token=0x6000FC0 RVA=0x22D85F0");
    }

    [Token(Token = "0x6000FC1")]
    [Address(RVA = "0x22D8820", Offset = "0x22D7220", VA = "0x1822D8820")]
    public Vector3 GetSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC1 token=0x6000FC1 RVA=0x22D8820");
    }

    [Token(Token = "0x6000FC2")]
    [Address(RVA = "0x22D8840", Offset = "0x22D7240", VA = "0x1822D8840")]
    public void OnDrawGizmos(Color color, float sizeCoef = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC2 token=0x6000FC2 RVA=0x22D8840");
    }

    [Token(Token = "0x6000FC3")]
    [Address(RVA = "0x22D8BA0", Offset = "0x22D75A0", VA = "0x1822D8BA0")]
    public void AddNeightbourhood(NavGraphVoxel voxeles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC3 token=0x6000FC3 RVA=0x22D8BA0");
    }

    [Token(Token = "0x6000FC4")]
    [Address(RVA = "0x22D8C70", Offset = "0x22D7670", VA = "0x1822D8C70", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC4 token=0x6000FC4 RVA=0x22D8C70");
    }

    [Token(Token = "0x6000FC5")]
    [Address(RVA = "0x22D8ED0", Offset = "0x22D78D0", VA = "0x1822D8ED0")]
    public void RemovePoint(NavGraphEditorPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000FC5 token=0x6000FC5 RVA=0x22D8ED0");
    }
}
