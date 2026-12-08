// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x200360E")]
public class WindowBreakingConfig : ScriptableObject
{
    [Serializable]
    [Token(Token = "0x200360F")]
    public class Polygon
    {
        [Token(Token = "0x40114FF")]
        [FieldOffset(Offset = "0x10")]
        public Vector2[] Points;

        [Token(Token = "0x4011500")]
        [FieldOffset(Offset = "0x18")]
        public float[] Distances;

        [Token(Token = "0x4011501")]
        [FieldOffset(Offset = "0x20")]
        public float[] RandomRanges;

        [Token(Token = "0x4011502")]
        [FieldOffset(Offset = "0x28")]
        public float Mass;

        [Token(Token = "0x4011503")]
        [FieldOffset(Offset = "0x2C")]
        public bool Intersects;

        [Token(Token = "0x6014BD5")]
        [Address(RVA = "0x13FCEC0", Offset = "0x13FB8C0", VA = "0x1813FCEC0")]
        public Polygon(Vector2[] points, float mass)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BD5 token=0x6014BD5 RVA=0x13FCEC0");
        }

        [Token(Token = "0x6014BD6")]
        [Address(RVA = "0x13FCF20", Offset = "0x13FB920", VA = "0x1813FCF20")]
        public Polygon CutPolygon(Vector4 box)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BD6 token=0x6014BD6 RVA=0x13FCF20");
        }

        [Token(Token = "0x6014BD7")]
        [Address(RVA = "0x13FD030", Offset = "0x13FBA30", VA = "0x1813FD030")]
        public Polygon CutPolygon(Vector4 box, Vector2 xAxis)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BD7 token=0x6014BD7 RVA=0x13FD030");
        }

        [Token(Token = "0x6014BD8")]
        [Address(RVA = "0x13FD220", Offset = "0x13FBC20", VA = "0x1813FD220")]
        public void DebugDraw(Color color)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BD8 token=0x6014BD8 RVA=0x13FD220");
        }
    }

    [Serializable]
    [Token(Token = "0x2003610")]
    public class Crack
    {
        [Token(Token = "0x4011504")]
        [FieldOffset(Offset = "0x10")]
        public Polygon[] Polygons;

        [Token(Token = "0x4011505")]
        [FieldOffset(Offset = "0x18")]
        public bool GetFromSelectedMeshes;

        [Token(Token = "0x4011506")]
        [FieldOffset(Offset = "0x1C")]
        public float Scale;

        [Token(Token = "0x4011507")]
        [FieldOffset(Offset = "0x20")]
        public GameObject Glass;

        [Token(Token = "0x6014BD9")]
        [Address(RVA = "0x13C3180", Offset = "0x13C1B80", VA = "0x1813C3180")]
        public Crack()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BD9 token=0x6014BD9 RVA=0x13C3180");
        }
    }

    [Token(Token = "0x2003611")]
    public class MeshPiece
    {
        [Token(Token = "0x4011508")]
        [FieldOffset(Offset = "0x10")]
        public int[] Triangles;

        [Token(Token = "0x4011509")]
        [FieldOffset(Offset = "0x18")]
        public Vector3[] Vertices;

        [Token(Token = "0x401150A")]
        [FieldOffset(Offset = "0x20")]
        public Vector3[] Normals;

        [Token(Token = "0x401150B")]
        [FieldOffset(Offset = "0x28")]
        public Vector2[] Uv;

        [Token(Token = "0x6014BDA")]
        [Address(RVA = "0x13FD480", Offset = "0x13FBE80", VA = "0x1813FD480")]
        public Mesh GetMesh(Vector2 center)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BDA token=0x6014BDA RVA=0x13FD480");
        }

        [Token(Token = "0x6014BDB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MeshPiece()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BDB token=0x6014BDB RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40114F9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly List<Vector2> Buffer0;

    [Token(Token = "0x40114FA")]
    [FieldOffset(Offset = "0x8")]
    private static readonly List<Vector2> Buffer1;

    [Token(Token = "0x40114FB")]
    [FieldOffset(Offset = "0x18")]
    public Crack[] Cracks;

    [Token(Token = "0x40114FC")]
    private const int RandomsCount = 128;

    [Token(Token = "0x40114FD")]
    [FieldOffset(Offset = "0x10")]
    private static Vector2[] _randoms;

    [Token(Token = "0x40114FE")]
    [FieldOffset(Offset = "0x18")]
    private static int _randomid;

    [Token(Token = "0x6014BBE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BBE token=0x6014BBE RVA=0x6C2000");
    }

    [Token(Token = "0x6014BBF")]
    [Address(RVA = "0x13DAF80", Offset = "0x13D9980", VA = "0x1813DAF80")]
    public static Mesh GenerateMesh(Vector2[] points, Vector2 center, float halfWith)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BBF token=0x6014BBF RVA=0x13DAF80");
    }

    [Token(Token = "0x6014BC0")]
    [Address(RVA = "0x13DB550", Offset = "0x13D9F50", VA = "0x1813DB550")]
    public static Mesh GenerateMesh(Vector2[] points, Vector2 center, bool swap, Vector2 uvMult, Vector2 uvAdd, Vector2 zSurfs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BC0 token=0x6014BC0 RVA=0x13DB550");
    }

    [Token(Token = "0x6014BC1")]
    [Address(RVA = "0x13DBC70", Offset = "0x13DA670", VA = "0x1813DBC70")]
    public static MeshPiece GenerateMeshPice(Vector2[] points, bool swap, Vector2 uvMult, Vector2 uvAdd, Vector2 zSurfs, float edgesWidth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BC1 token=0x6014BC1 RVA=0x13DBC70");
    }

    [Token(Token = "0x6014BC2")]
    [Address(RVA = "0x13DC670", Offset = "0x13DB070", VA = "0x1813DC670")]
    public static Mesh CombineMeshPieces(MeshPiece[] pieces)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BC2 token=0x6014BC2 RVA=0x13DC670");
    }

    [Token(Token = "0x6014BC3")]
    [Address(RVA = "0x13DCC20", Offset = "0x13DB620", VA = "0x1813DCC20")]
    public static Polygon GetPolygonFormMesh(Mesh mesh, float scale)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BC3 token=0x6014BC3 RVA=0x13DCC20");
    }

    [Token(Token = "0x6014BC4")]
    [Address(RVA = "0x13DDAE0", Offset = "0x13DC4E0", VA = "0x1813DDAE0")]
    private static int CutLine(ref Vector2 p0, ref Vector2 p1, Vector4 box)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BC4 token=0x6014BC4 RVA=0x13DDAE0");
    }

    [Token(Token = "0x6014BC5")]
    [Address(RVA = "0x13DDCB0", Offset = "0x13DC6B0", VA = "0x1813DDCB0")]
    private static int CutLine(ref Vector2 p0, ref Vector2 p1, bool xAxis, bool positive, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BC5 token=0x6014BC5 RVA=0x13DDCB0");
    }

    [Token(Token = "0x6014BC6")]
    [Address(RVA = "0x13DDFE0", Offset = "0x13DC9E0", VA = "0x1813DDFE0")]
    private static Vector2 IntersectLine(Vector2 pIn, Vector2 pOut, bool xAxis, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BC6 token=0x6014BC6 RVA=0x13DDFE0");
    }

    [Token(Token = "0x6014BC7")]
    [Address(RVA = "0x13DE050", Offset = "0x13DCA50", VA = "0x1813DE050")]
    private static void CutPolygon(List<Vector2> newList, List<Vector2> points, bool xAxis, bool positive, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BC7 token=0x6014BC7 RVA=0x13DE050");
    }

    [Token(Token = "0x6014BC8")]
    [Address(RVA = "0x13DE410", Offset = "0x13DCE10", VA = "0x1813DE410")]
    public static Vector2 GetXAxis(float angle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BC8 token=0x6014BC8 RVA=0x13DE410");
    }

    [Token(Token = "0x6014BC9")]
    [Address(RVA = "0x13DE460", Offset = "0x13DCE60", VA = "0x1813DE460")]
    private static Vector2[] RotatePoints(Vector2[] points, Vector2 xAxis)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BC9 token=0x6014BC9 RVA=0x13DE460");
    }

    [Token(Token = "0x6014BCA")]
    [Address(RVA = "0x13DE550", Offset = "0x13DCF50", VA = "0x1813DE550")]
    private static Vector2[] CutPolygon(Vector2[] points, Vector4 box, out bool noIntersects)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BCA token=0x6014BCA RVA=0x13DE550");
    }

    [Token(Token = "0x6014BCB")]
    [Address(RVA = "0x13DEC10", Offset = "0x13DD610", VA = "0x1813DEC10")]
    private static int PolygonInOut(Vector2[] points, Vector4 box)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BCB token=0x6014BCB RVA=0x13DEC10");
    }

    [Token(Token = "0x6014BCC")]
    [Address(RVA = "0x13DECC0", Offset = "0x13DD6C0", VA = "0x1813DECC0")]
    private static int PolygonInOut(List<Vector2> points, bool xAxis, bool positive, float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BCC token=0x6014BCC RVA=0x13DECC0");
    }

    [Token(Token = "0x6014BCD")]
    [Address(RVA = "0x13DEE20", Offset = "0x13DD820", VA = "0x1813DEE20")]
    private static int[] GenerateTriangles(Vector2[] points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BCD token=0x6014BCD RVA=0x13DEE20");
    }

    [Token(Token = "0x6014BCE")]
    [Address(RVA = "0x13DEEE0", Offset = "0x13DD8E0", VA = "0x1813DEEE0")]
    private static float PolygonArea(Vector2[] points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BCE token=0x6014BCE RVA=0x13DEEE0");
    }

    [Token(Token = "0x6014BCF")]
    [Address(RVA = "0x13DEF60", Offset = "0x13DD960", VA = "0x1813DEF60")]
    private static void DetectPlane(Vector3[] points, out int axisX, out int axisY)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BCF token=0x6014BCF RVA=0x13DEF60");
    }

    [Token(Token = "0x6014BD0")]
    [Address(RVA = "0x13DF180", Offset = "0x13DDB80", VA = "0x1813DF180")]
    public static void DetectPlane(Vector3 size, out int axisX, out int axisY)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BD0 token=0x6014BD0 RVA=0x13DF180");
    }

    [Token(Token = "0x6014BD1")]
    [Address(RVA = "0x13DF220", Offset = "0x13DDC20", VA = "0x1813DF220")]
    public static void DetectPlane(Vector3 size, out int axisX, out int axisY, out int axisZ)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BD1 token=0x6014BD1 RVA=0x13DF220");
    }

    [Token(Token = "0x6014BD2")]
    [Address(RVA = "0x13DF330", Offset = "0x13DDD30", VA = "0x1813DF330")]
    private static Vector2[] GetRandoms(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BD2 token=0x6014BD2 RVA=0x13DF330");
    }

    [Token(Token = "0x6014BD3")]
    [Address(RVA = "0x9624C0", Offset = "0x960EC0", VA = "0x1809624C0")]
    public WindowBreakingConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BD3 token=0x6014BD3 RVA=0x9624C0");
    }

    [Token(Token = "0x6014BD4")]
    [Address(RVA = "0x13DF4C0", Offset = "0x13DDEC0", VA = "0x1813DF4C0")]
    static WindowBreakingConfig()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014BD4 token=0x6014BD4 RVA=0x13DF4C0");
    }
}
