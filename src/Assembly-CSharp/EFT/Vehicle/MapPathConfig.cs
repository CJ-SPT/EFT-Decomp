// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vehicle;

[Serializable]
[Token(Token = "0x2003212")]
[ExecuteInEditMode]
public class MapPathConfig : MonoBehaviour
{
    [Token(Token = "0x401039C")]
    [FieldOffset(Offset = "0x20")]
    public BTRMapPath PathsConfiguration;

    [Token(Token = "0x401039D")]
    [FieldOffset(Offset = "0x70")]
    public List<PathSpline> PathSplines;

    [Token(Token = "0x401039E")]
    [FieldOffset(Offset = "0x78")]
    public List<PathDestination> PathDestinations;

    [Token(Token = "0x401039F")]
    [FieldOffset(Offset = "0x80")]
    public Vector3 DepotPosition;

    [Token(Token = "0x601300D")]
    [Address(RVA = "0x11E3430", Offset = "0x11E1E30", VA = "0x1811E3430")]
    public void DeletePartSpline(PathSpline pathSpline)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601300D token=0x601300D RVA=0x11E3430");
    }

    [Token(Token = "0x601300E")]
    [Address(RVA = "0x11E3540", Offset = "0x11E1F40", VA = "0x1811E3540")]
    public PathSpline CreateNewPathSpline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601300E token=0x601300E RVA=0x11E3540");
    }

    [Token(Token = "0x601300F")]
    [Address(RVA = "0x11E36D0", Offset = "0x11E20D0", VA = "0x1811E36D0")]
    public PathSpline AddNewPartSpline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601300F token=0x601300F RVA=0x11E36D0");
    }

    [Token(Token = "0x6013010")]
    [Address(RVA = "0x11E3890", Offset = "0x11E2290", VA = "0x1811E3890")]
    public void DeletePathDestination(PathDestination pathDestination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013010 token=0x6013010 RVA=0x11E3890");
    }

    [Token(Token = "0x6013011")]
    [Address(RVA = "0x11E39E0", Offset = "0x11E23E0", VA = "0x1811E39E0")]
    public PathDestination AddNewPathDestination()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013011 token=0x6013011 RVA=0x11E39E0");
    }

    [Token(Token = "0x6013012")]
    [Address(RVA = "0x11E3B70", Offset = "0x11E2570", VA = "0x1811E3B70")]
    public Dictionary<string, PathPartBase> GetPathParts(List<string> partsID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013012 token=0x6013012 RVA=0x11E3B70");
    }

    [Token(Token = "0x6013013")]
    [Address(RVA = "0x11E3FE0", Offset = "0x11E29E0", VA = "0x1811E3FE0")]
    public PathPartBase GetPartPathByID(string id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013013 token=0x6013013 RVA=0x11E3FE0");
    }

    [Token(Token = "0x6013014")]
    [Address(RVA = "0x11E4350", Offset = "0x11E2D50", VA = "0x1811E4350")]
    public PathSpline GetPathSplineByPoints(string currentDestinationPointID, string targetDestinationPointID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013014 token=0x6013014 RVA=0x11E4350");
    }

    [Token(Token = "0x6013015")]
    [Address(RVA = "0x11E4580", Offset = "0x11E2F80", VA = "0x1811E4580")]
    public string MakePathSplineIDByPoints(string p1ID, string p2ID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013015 token=0x6013015 RVA=0x11E4580");
    }

    [Token(Token = "0x6013016")]
    [Address(RVA = "0x11E45F0", Offset = "0x11E2FF0", VA = "0x1811E45F0")]
    public void SetMapPathConfigsFromServerData(BTRMapPath pathConfig)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013016 token=0x6013016 RVA=0x11E45F0");
    }

    [Token(Token = "0x6013017")]
    [Address(RVA = "0x11E4670", Offset = "0x11E3070", VA = "0x1811E4670")]
    public MapPathConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013017 token=0x6013017 RVA=0x11E4670");
    }
}
