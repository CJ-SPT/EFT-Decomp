// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace BSG.Unity.Wires;

[Token(Token = "0x200000C")]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class WireSplineGenerator : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x200000D")]
    public class Wire
    {
        [Token(Token = "0x4000056")]
        [FieldOffset(Offset = "0x10")]
        public Vector3[] Positins;

        [Token(Token = "0x4000057")]
        [FieldOffset(Offset = "0x18")]
        public Vector3[] Normals;

        [Token(Token = "0x4000058")]
        [FieldOffset(Offset = "0x20")]
        public int Parts;

        [Token(Token = "0x4000059")]
        [FieldOffset(Offset = "0x28")]
        private Vector3[] _optimized;

        [Token(Token = "0x6000016")]
        [Address(RVA = "0x26395E0", Offset = "0x2637FE0", VA = "0x1826395E0")]
        public void GeneratePoints(float error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x26395E0");
        }

        [Token(Token = "0x6000017")]
        [Address(RVA = "0x2639660", Offset = "0x2638060", VA = "0x182639660")]
        public int GetTrianglesCount(Shape shape)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0x2639660");
        }

        [Token(Token = "0x6000018")]
        [Address(RVA = "0x26396A0", Offset = "0x26380A0", VA = "0x1826396A0")]
        public int GetVerticesCount(Shape shape)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=0x26396A0");
        }

        [Token(Token = "0x6000019")]
        [Address(RVA = "0x26396D0", Offset = "0x26380D0", VA = "0x1826396D0")]
        public void Generate(Shape shape, ref int vIndex, ref int tIndex, int[] triangles, Vector3[] positions, Vector2[] uv0, float error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000019 token=0x6000019 RVA=0x26396D0");
        }

        [Token(Token = "0x600001A")]
        [Address(RVA = "0x2639750", Offset = "0x2638150", VA = "0x182639750")]
        public Point[] GeneratePoints(Vector3[] positions)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001A token=0x600001A RVA=0x2639750");
        }

        [Token(Token = "0x600001B")]
        [Address(RVA = "0x263A1B0", Offset = "0x2638BB0", VA = "0x18263A1B0")]
        public static void Generate(
            Shape shape,
            Point[] points,
            ref int vIndex,
            ref int tIndex,
            int[] triangles,
            Vector3[] positions,
            Vector2[] uv0
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001B token=0x600001B RVA=0x263A1B0");
        }

        [Token(Token = "0x600001C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Wire()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001C token=0x600001C RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200000E")]
    public class Shape
    {
        [Token(Token = "0x400005A")]
        [FieldOffset(Offset = "0x10")]
        public Vector2[] Vertices;

        [Token(Token = "0x400005B")]
        [FieldOffset(Offset = "0x18")]
        public float[] Uv;

        [Token(Token = "0x400005C")]
        [FieldOffset(Offset = "0x20")]
        public int[] TrisA;

        [Token(Token = "0x400005D")]
        [FieldOffset(Offset = "0x28")]
        public int[] TrisB;

        [Token(Token = "0x600001D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public Shape()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600001D token=0x600001D RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200000F")]
    public struct Point
    {
        [Token(Token = "0x400005E")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 Position;

        [Token(Token = "0x400005F")]
        [FieldOffset(Offset = "0xC")]
        public Vector3 Upward;

        [Token(Token = "0x4000060")]
        [FieldOffset(Offset = "0x18")]
        public Vector3 Right;
    }

    [Token(Token = "0x4000050")]
    [FieldOffset(Offset = "0x20")]
    public Wire[] Wires;

    [Token(Token = "0x4000051")]
    [FieldOffset(Offset = "0x28")]
    public int ShapeDetails;

    [Token(Token = "0x4000052")]
    [FieldOffset(Offset = "0x2C")]
    public float ShapeSize;

    [Token(Token = "0x4000053")]
    [FieldOffset(Offset = "0x30")]
    public float Error;

    [Token(Token = "0x4000054")]
    [FieldOffset(Offset = "0x38")]
    private MeshFilter _meshFilter;

    [Token(Token = "0x4000055")]
    [FieldOffset(Offset = "0x40")]
    public Mesh Mesh;

    [Token(Token = "0x600000C")]
    [Address(RVA = "0x26378F0", Offset = "0x26362F0", VA = "0x1826378F0")]
    private static Shape CreateShape(int details, float size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0x26378F0");
    }

    [Token(Token = "0x600000D")]
    [Address(RVA = "0x2637FD0", Offset = "0x26369D0", VA = "0x182637FD0")]
    public void Generate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x2637FD0");
    }

    [Token(Token = "0x600000E")]
    [Address(RVA = "0x2638870", Offset = "0x2637270", VA = "0x182638870")]
    private static Vector3[] GetPoints(Wire wire)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x2638870");
    }

    [Token(Token = "0x600000F")]
    [Address(RVA = "0x2638C40", Offset = "0x2637640", VA = "0x182638C40")]
    public static Vector3[] GetPoints(Vector3 p0, Vector3 p1, Vector3 n0, Vector3 n1, int parts)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000F token=0x600000F RVA=0x2638C40");
    }

    [Token(Token = "0x6000010")]
    [Address(RVA = "0x2638F20", Offset = "0x2637920", VA = "0x182638F20")]
    private static Vector3[] Optimize(Vector3[] points, float error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000010 token=0x6000010 RVA=0x2638F20");
    }

    [Token(Token = "0x6000011")]
    [Address(RVA = "0x2639040", Offset = "0x2637A40", VA = "0x182639040")]
    private static void Optimize(LinkedList<Vector3> points, float error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000011 token=0x6000011 RVA=0x2639040");
    }

    [Token(Token = "0x6000012")]
    [Address(RVA = "0x1EE3FE0", Offset = "0x1EE29E0", VA = "0x181EE3FE0")]
    public static Vector3 GetCurve(float t, Vector3 p0, Vector3 n0, Vector3 n1, Vector3 p1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x1EE3FE0");
    }

    [Token(Token = "0x6000013")]
    [Address(RVA = "0x1EE3FE0", Offset = "0x1EE29E0", VA = "0x181EE3FE0")]
    private static Vector3 Hermite(float t, Vector3 p0, Vector3 m0, Vector3 m1, Vector3 p1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x1EE3FE0");
    }

    [Token(Token = "0x6000014")]
    [Address(RVA = "0x2639420", Offset = "0x2637E20", VA = "0x182639420")]
    private static Vector3 Bezier(float t, Vector3 p0, Vector3 n0, Vector3 n1, Vector3 p1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x2639420");
    }

    [Token(Token = "0x6000015")]
    [Address(RVA = "0x2639580", Offset = "0x2637F80", VA = "0x182639580")]
    public WireSplineGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x2639580");
    }
}
