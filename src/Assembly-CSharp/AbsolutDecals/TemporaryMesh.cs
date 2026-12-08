// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace AbsolutDecals;

[Token(Token = "0x2000F72")]
public class TemporaryMesh
{
    [Serializable]
    [Token(Token = "0x2000F73")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400603B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400603C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Comparison<DecalMeshVertexData> _003C_003E9__27_0;

        [Token(Token = "0x400603D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Comparison<DecalMeshVertexData> _003C_003E9__27_1;

        [Token(Token = "0x600688D")]
        [Address(RVA = "0x2107160", Offset = "0x2105B60", VA = "0x182107160")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600688D token=0x600688D RVA=0x2107160");
        }

        [Token(Token = "0x600688E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600688E token=0x600688E RVA=0x6C2000");
        }

        [Token(Token = "0x600688F")]
        [Address(RVA = "0x2107200", Offset = "0x2105C00", VA = "0x182107200")]
        internal int _003CMakeMesh_003Eb__27_0(DecalMeshVertexData x, DecalMeshVertexData y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600688F token=0x600688F RVA=0x2107200");
        }

        [Token(Token = "0x6006890")]
        [Address(RVA = "0x2107250", Offset = "0x2105C50", VA = "0x182107250")]
        internal int _003CMakeMesh_003Eb__27_1(DecalMeshVertexData x, DecalMeshVertexData y)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006890 token=0x6006890 RVA=0x2107250");
        }
    }

    [Token(Token = "0x400602D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public Vector3[] _vertices;

    [Token(Token = "0x400602E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public int[] Triangles;

    [Token(Token = "0x400602F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public Vector3[] Normals;

    [Token(Token = "0x4006030")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public Vector2[] UV;

    [Token(Token = "0x4006031")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public bool IsSkinned;

    [Token(Token = "0x4006032")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public Matrix4x4[] BindPoses;

    [Token(Token = "0x4006033")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public BoneWeight[] BoneWeights;

    [Token(Token = "0x4006034")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Vector2 UvOffset;

    [Token(Token = "0x4006035")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    public Transform[] Bones;

    [Token(Token = "0x4006036")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public Transform DecalTransform;

    [Token(Token = "0x4006037")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [CompilerGenerated]
    private bool IsFromStatic__BackingField;

    [Token(Token = "0x4006038")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public Vector3[] WorldVertices;

    [Token(Token = "0x4006039")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public Vector3[] WorldNormals;

    [Token(Token = "0x400603A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private int VertexCount__BackingField;

    [Token(Token = "0x17001025")]
    public bool IsFromStatic
    {
        [Token(Token = "0x600687E")]
        [Address(RVA = "0xC20910", Offset = "0xC1F310", VA = "0x180C20910")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600687E nativeRVA=0xC20910.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsFromStatic__BackingField;
        }
        [Token(Token = "0x600687F")]
        [Address(RVA = "0xC20920", Offset = "0xC1F320", VA = "0x180C20920")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600687F nativeRVA=0xC20920.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsFromStatic__BackingField = value;
        }
    }

    [Token(Token = "0x17001026")]
    public Vector3[] Vertices
    {
        [Token(Token = "0x6006880")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x06006880 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._vertices;
        }
        [Token(Token = "0x6006881")]
        [Address(RVA = "0x2103310", Offset = "0x2101D10", VA = "0x182103310")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006881 token=0x6006881 RVA=0x2103310"); }
    }

    [Token(Token = "0x17001027")]
    public int VertexCount
    {
        [Token(Token = "0x6006884")]
        [Address(RVA = "0xFCDD40", Offset = "0xFCC740", VA = "0x180FCDD40")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006884 nativeRVA=0xFCDD40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.VertexCount__BackingField;
        }
        [Token(Token = "0x6006885")]
        [Address(RVA = "0xFCDD50", Offset = "0xFCC750", VA = "0x180FCDD50")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006885 nativeRVA=0xFCDD50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.VertexCount__BackingField = value;
        }
    }

    [Token(Token = "0x6006882")]
    [Address(RVA = "0x2103370", Offset = "0x2101D70", VA = "0x182103370")]
    public TemporaryMesh(
        Vector3[] vertices,
        int[] triangles,
        Vector3[] normals,
        Vector2[] uv,
        [Optional] Vector3[] worldVertices,
        [Optional] Vector3[] worldNormals
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006882 token=0x6006882 RVA=0x2103370");
    }

    [Token(Token = "0x6006883")]
    [Address(RVA = "0x21035D0", Offset = "0x2101FD0", VA = "0x1821035D0")]
    public TemporaryMesh(Mesh mesh, [Optional] [DefaultParameterValue(false)] bool isFromStatic, [Optional] Transform objectTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006883 token=0x6006883 RVA=0x21035D0");
    }

    [Token(Token = "0x6006886")]
    [Address(RVA = "0x2103CA0", Offset = "0x21026A0", VA = "0x182103CA0")]
    public static TemporaryMesh operator +(TemporaryMesh lhs, TemporaryMesh rhs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006886 token=0x6006886 RVA=0x2103CA0");
    }

    [Token(Token = "0x6006887")]
    [Address(RVA = "0x21043C0", Offset = "0x2102DC0", VA = "0x1821043C0")]
    public static Mesh operator +(Mesh lhs, TemporaryMesh rhs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006887 token=0x6006887 RVA=0x21043C0");
    }

    [Token(Token = "0x6006888")]
    [Address(RVA = "0x2104D40", Offset = "0x2103740", VA = "0x182104D40")]
    public static TemporaryMesh MakeMesh(
        List<Vector3> verticesList,
        List<Vector3> projectorVertsList,
        Vector3 normal,
        DecalProjector.ProjectionDirections projectionDirection,
        Vector3 projectionDirectionVector,
        Vector2[] decalUv,
        float offset,
        bool isInProjectorSpace,
        [Optional] List<BoneWeight> boneWeights,
        [Optional] Transform relativeTransform
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006888 token=0x6006888 RVA=0x2104D40");
    }

    [Token(Token = "0x6006889")]
    [Address(RVA = "0x2106130", Offset = "0x2104B30", VA = "0x182106130")]
    public static Vector2 GetUv(Vector3 projectorLocalVertices, DecalProjector.ProjectionDirections direction, Vector2[] decalUv)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006889 token=0x6006889 RVA=0x2106130");
    }

    [Token(Token = "0x600688A")]
    [Address(RVA = "0x21063A0", Offset = "0x2104DA0", VA = "0x1821063A0")]
    public static TemporaryMesh TerrainToMesh(TerrainData terrain, Transform terrainTransform, int terrainResolutionPow = 3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600688A token=0x600688A RVA=0x21063A0");
    }

    [Token(Token = "0x600688B")]
    [Address(RVA = "0x2106FA0", Offset = "0x21059A0", VA = "0x182106FA0")]
    public Mesh ToMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600688B token=0x600688B RVA=0x2106FA0");
    }

    [Token(Token = "0x600688C")]
    [Address(RVA = "0x2107110", Offset = "0x2105B10", VA = "0x182107110")]
    static TemporaryMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600688C token=0x600688C RVA=0x2107110");
    }
}
