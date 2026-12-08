// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x2001693")]
public abstract class SmoothPathGenerator : PathGenerator
{
    [Token(Token = "0x400873A")]
    [FieldOffset(Offset = "0x20")]
    public int JointSmoothing;

    [Token(Token = "0x400873B")]
    [FieldOffset(Offset = "0x24")]
    public float JointSize;

    [Token(Token = "0x400873C")]
    [FieldOffset(Offset = "0x28")]
    protected List<int> SkipJoints;

    [Token(Token = "0x400873D")]
    [FieldOffset(Offset = "0x30")]
    private readonly List<Vector3> _innerTmpCenters;

    [Token(Token = "0x400873E")]
    [FieldOffset(Offset = "0x38")]
    protected List<Vector3> TmpCenters;

    [Token(Token = "0x400873F")]
    [FieldOffset(Offset = "0x40")]
    private MeshFilter _meshFilter;

    [Token(Token = "0x4008740")]
    [FieldOffset(Offset = "0x48")]
    private Mesh _cleanMesh;

    [Token(Token = "0x1700158F")]
    protected virtual int JointSmoothingLink
    {
        [Token(Token = "0x600927B")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0", Slot = "6")]
        get
        {
            // Reimplemented token=0x0600927B nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.JointSmoothing;
        }
    }

    [Token(Token = "0x17001590")]
    protected virtual float JointSizeLink
    {
        [Token(Token = "0x600927C")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "7")]
        get
        {
            // Reimplemented token=0x0600927C nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.JointSize;
        }
    }

    [Token(Token = "0x600927D")]
    [Address(RVA = "0x24CA230", Offset = "0x24C8C30", VA = "0x1824CA230", Slot = "5")]
    public override void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600927D token=0x600927D RVA=0x24CA230");
    }

    [Token(Token = "0x600927E")]
    [Address(RVA = "0xD30740", Offset = "0xD2F140", VA = "0x180D30740")]
    public void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600927E token=0x600927E RVA=0xD30740");
    }

    [Token(Token = "0x600927F")]
    [Address(RVA = "0x24CA290", Offset = "0x24C8C90", VA = "0x1824CA290")]
    protected bool EnsureMeshFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600927F token=0x600927F RVA=0x24CA290");
    }

    [Token(Token = "0x6009280")]
    [Address(RVA = "0x24CA470", Offset = "0x24C8E70", VA = "0x1824CA470")]
    public void SetMesh(Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009280 token=0x6009280 RVA=0x24CA470");
    }

    [Token(Token = "0x6009281")]
    [Address(RVA = "0x24CA5E0", Offset = "0x24C8FE0", VA = "0x1824CA5E0")]
    protected Quaternion LookRotation(Vector3 diff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009281 token=0x6009281 RVA=0x24CA5E0");
    }

    [Token(Token = "0x6009282")]
    [Address(RVA = "0x24CA7A0", Offset = "0x24C91A0", VA = "0x1824CA7A0")]
    private void AddJointSegments(Vector3 from, Vector3 curr, Vector3 to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009282 token=0x6009282 RVA=0x24CA7A0");
    }

    [Token(Token = "0x6009283")]
    [Address(RVA = "0x24CAB30", Offset = "0x24C9530", VA = "0x1824CAB30")]
    protected void ModifyPath(Vector3[] path, bool closed, List<Vector3> res)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009283 token=0x6009283 RVA=0x24CAB30");
    }

    [Token(Token = "0x6009284")]
    [Address(RVA = "0x24CB440", Offset = "0x24C9E40", VA = "0x1824CB440")]
    protected void ModifyPath(Vector3[] path, bool closed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009284 token=0x6009284 RVA=0x24CB440");
    }

    [Token(Token = "0x6009285")]
    [Address(RVA = "0x24CB460", Offset = "0x24C9E60", VA = "0x1824CB460")]
    protected SmoothPathGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009285 token=0x6009285 RVA=0x24CB460");
    }
}
