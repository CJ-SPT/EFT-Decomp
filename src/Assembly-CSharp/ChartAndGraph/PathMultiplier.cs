// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x2001692")]
public class PathMultiplier
{
    [Token(Token = "0x4008735")]
    [FieldOffset(Offset = "0x10")]
    public int JointSmoothing;

    [Token(Token = "0x4008736")]
    [FieldOffset(Offset = "0x14")]
    public float JointSize;

    [Token(Token = "0x4008737")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<Vector3> _innerTmpCenters;

    [Token(Token = "0x4008738")]
    [FieldOffset(Offset = "0x20")]
    protected List<Vector3> TmpCenters;

    [Token(Token = "0x4008739")]
    [FieldOffset(Offset = "0x28")]
    protected List<Vector3> MultipliedPath;

    [Token(Token = "0x6009274")]
    [Address(RVA = "0x24C9010", Offset = "0x24C7A10", VA = "0x1824C9010")]
    protected Quaternion LookRotation(Vector3 diff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009274 token=0x6009274 RVA=0x24C9010");
    }

    [Token(Token = "0x6009275")]
    [Address(RVA = "0x24C9160", Offset = "0x24C7B60", VA = "0x1824C9160")]
    private void AddJointSegments(Vector3 from, Vector3 curr, Vector3 to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009275 token=0x6009275 RVA=0x24C9160");
    }

    [Token(Token = "0x6009276")]
    [Address(RVA = "0x24C94A0", Offset = "0x24C7EA0", VA = "0x1824C94A0")]
    private void AddCenters(Vector3 translation, float scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009276 token=0x6009276 RVA=0x24C94A0");
    }

    [Token(Token = "0x6009277")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void ApplyToMesh(WorldSpaceChartMesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009277 token=0x6009277 RVA=0x6C2000");
    }

    [Token(Token = "0x6009278")]
    [Address(RVA = "0x24C9710", Offset = "0x24C8110", VA = "0x1824C9710")]
    public void MultiplyPath(Vector3[] paths)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009278 token=0x6009278 RVA=0x24C9710");
    }

    [Token(Token = "0x6009279")]
    [Address(RVA = "0x24C97E0", Offset = "0x24C81E0", VA = "0x1824C97E0")]
    public void ModifyPath(Vector3[] path, bool closed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009279 token=0x6009279 RVA=0x24C97E0");
    }

    [Token(Token = "0x600927A")]
    [Address(RVA = "0x24CA070", Offset = "0x24C8A70", VA = "0x1824CA070")]
    public PathMultiplier()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600927A token=0x600927A RVA=0x24CA070");
    }
}
