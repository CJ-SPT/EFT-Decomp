// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000C0E")]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
[Obsolete("This component is obsolete. Use BSG.Tools.Roads.RoadsGenerator instead or try 'Create New Roads As Sibling' in context menu")]
public class RoadSplineGenerator : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000C0F")]
    public class Road
    {
        [Token(Token = "0x400482E")]
        [FieldOffset(Offset = "0x10")]
        public RoadSplineGenerator Parent;

        [Token(Token = "0x400482F")]
        [FieldOffset(Offset = "0x18")]
        public Vector3[] Positins;

        [Token(Token = "0x4004830")]
        [FieldOffset(Offset = "0x20")]
        public Vector3[] Normals;

        [Token(Token = "0x4004831")]
        [FieldOffset(Offset = "0x28")]
        public int Parts;

        [Token(Token = "0x4004832")]
        [FieldOffset(Offset = "0x30")]
        public Vector3[] Optimized;

        [Token(Token = "0x4004833")]
        [FieldOffset(Offset = "0x38")]
        public float[] OptimizedVals;

        [Token(Token = "0x4004834")]
        [FieldOffset(Offset = "0x40")]
        public float Width;

        [Token(Token = "0x4004835")]
        [FieldOffset(Offset = "0x44")]
        public int WidthParts;

        [Token(Token = "0x4004836")]
        [FieldOffset(Offset = "0x48")]
        public float[] WidthVals;

        [Token(Token = "0x4004837")]
        [FieldOffset(Offset = "0x50")]
        public bool UseWidthVals;

        [Token(Token = "0x4004838")]
        [FieldOffset(Offset = "0x54")]
        public float TexDensity;

        [Token(Token = "0x4004839")]
        [FieldOffset(Offset = "0x58")]
        public float TexXDensity;

        [Token(Token = "0x400483A")]
        [FieldOffset(Offset = "0x5C")]
        public Vector4 Borders;

        [Token(Token = "0x400483B")]
        [FieldOffset(Offset = "0x6C")]
        public int LodsCount;

        [Token(Token = "0x400483C")]
        [FieldOffset(Offset = "0x70")]
        [SerializeField]
        private bool _hold;

        [Token(Token = "0x400483D")]
        [FieldOffset(Offset = "0x74")]
        public int LastVertId;

        [Token(Token = "0x400483E")]
        [FieldOffset(Offset = "0x78")]
        public bool UseCurve;

        [Token(Token = "0x400483F")]
        [FieldOffset(Offset = "0x80")]
        public AnimationCurve WidthCurve;

        [Token(Token = "0x4004840")]
        [FieldOffset(Offset = "0x88")]
        private int _verticesDelta;

        [Token(Token = "0x17000D17")]
        public bool Hold
        {
            [Token(Token = "0x6005547")]
            [Address(RVA = "0x1194870", Offset = "0x1193270", VA = "0x181194870")]
            get
            {
                // Reimplemented token=0x06005547 nativeRVA=0x1194870.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this._hold;
            }
            [Token(Token = "0x6005548")]
            [Address(RVA = "0x1EE5BE0", Offset = "0x1EE45E0", VA = "0x181EE5BE0")]
            set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005548 token=0x6005548 RVA=0x1EE5BE0"); }
        }

        [Token(Token = "0x6005549")]
        [Address(RVA = "0x1EE5E60", Offset = "0x1EE4860", VA = "0x181EE5E60")]
        public void GeneratePoints(float error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005549 token=0x6005549 RVA=0x1EE5E60");
        }

        [Token(Token = "0x600554A")]
        [Address(RVA = "0x1EE60A0", Offset = "0x1EE4AA0", VA = "0x181EE60A0")]
        public int GetTrianglesCount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600554A token=0x600554A RVA=0x1EE60A0");
        }

        [Token(Token = "0x600554B")]
        [Address(RVA = "0x1EE60D0", Offset = "0x1EE4AD0", VA = "0x181EE60D0")]
        public int GetVerticesCount()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600554B token=0x600554B RVA=0x1EE60D0");
        }

        [Token(Token = "0x600554C")]
        [Address(RVA = "0x1EE6100", Offset = "0x1EE4B00", VA = "0x181EE6100")]
        public void Generate(
            ref int vIndex,
            ref int tIndex,
            int[] triangles,
            Vector3[] positions,
            Vector4[] tangents,
            Vector2[] uv0,
            Color32[] colors,
            Color32[] oldColors,
            float error,
            bool lodGeneration
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600554C token=0x600554C RVA=0x1EE6100");
        }

        [Token(Token = "0x600554D")]
        [Address(RVA = "0x1EE6250", Offset = "0x1EE4C50", VA = "0x181EE6250")]
        public float[] GetVals()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600554D token=0x600554D RVA=0x1EE6250");
        }

        [Token(Token = "0x600554E")]
        [Address(RVA = "0x1EE6300", Offset = "0x1EE4D00", VA = "0x181EE6300")]
        public void ResetVerticesDelta()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600554E token=0x600554E RVA=0x1EE6300");
        }

        [Token(Token = "0x600554F")]
        [Address(RVA = "0x1EE6310", Offset = "0x1EE4D10", VA = "0x181EE6310")]
        private void Generate(
            Point[] points,
            float[] vals,
            ref int vIndex,
            ref int tIndex,
            int[] triangles,
            Vector3[] positions,
            Vector4[] tangents,
            Vector2[] uv0,
            Color32[] colors
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600554F token=0x600554F RVA=0x1EE6310");
        }

        [Token(Token = "0x6005550")]
        [Address(RVA = "0x1EE6D10", Offset = "0x1EE5710", VA = "0x181EE6D10")]
        public Road()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005550 token=0x6005550 RVA=0x1EE6D10");
        }
    }

    [Token(Token = "0x2000C10")]
    public struct Point
    {
        [Token(Token = "0x4004841")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 Position;

        [Token(Token = "0x4004842")]
        [FieldOffset(Offset = "0xC")]
        public Vector3 Right;

        [Token(Token = "0x4004843")]
        [FieldOffset(Offset = "0x18")]
        public float NextDist;
    }

    [Token(Token = "0x4004823")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_OnGenerate;

    [Token(Token = "0x4004824")]
    [FieldOffset(Offset = "0x28")]
    public Road[] Roads;

    [Token(Token = "0x4004825")]
    [FieldOffset(Offset = "0x30")]
    public float Error;

    [Token(Token = "0x4004826")]
    [FieldOffset(Offset = "0x34")]
    public int MaxOptimization;

    [Token(Token = "0x4004827")]
    [FieldOffset(Offset = "0x38")]
    public float TerrainOffset;

    [Token(Token = "0x4004828")]
    [FieldOffset(Offset = "0x3C")]
    public LayerMask Mask;

    [Token(Token = "0x4004829")]
    [FieldOffset(Offset = "0x40")]
    public bool SplitForLods;

    [Token(Token = "0x400482A")]
    [FieldOffset(Offset = "0x44")]
    public float CullingRate;

    [Token(Token = "0x400482B")]
    [FieldOffset(Offset = "0x48")]
    public bool LockGeneration;

    [Token(Token = "0x400482C")]
    [FieldOffset(Offset = "0x50")]
    private MeshFilter _meshFilter;

    [Token(Token = "0x400482D")]
    [FieldOffset(Offset = "0x58")]
    public Mesh Mesh;

    [Token(Token = "0x1400010D")]
    public event Action OnGenerate
    {
        [Token(Token = "0x600552C")]
        [Address(RVA = "0x1EDF540", Offset = "0x1EDDF40", VA = "0x181EDF540")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600552C token=0x600552C RVA=0x1EDF540"); }
        [Token(Token = "0x600552D")]
        [Address(RVA = "0x1EDF630", Offset = "0x1EDE030", VA = "0x181EDF630")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600552D token=0x600552D RVA=0x1EDF630"); }
    }

    [Token(Token = "0x600552E")]
    [Address(RVA = "0x1EDF720", Offset = "0x1EDE120", VA = "0x181EDF720")]
    public Mesh GetMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600552E token=0x600552E RVA=0x1EDF720");
    }

    [Token(Token = "0x600552F")]
    [Address(RVA = "0x1EDF880", Offset = "0x1EDE280", VA = "0x181EDF880")]
    public void Generate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600552F token=0x600552F RVA=0x1EDF880");
    }

    [Token(Token = "0x6005530")]
    [Address(RVA = "0x1EE0630", Offset = "0x1EDF030", VA = "0x181EE0630")]
    private static void Split(Vector2[] uv, int widthVerts, int count, out int[] starts, out int[] lengths)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005530 token=0x6005530 RVA=0x1EE0630");
    }

    [Token(Token = "0x6005531")]
    [Address(RVA = "0x1EE0870", Offset = "0x1EDF270", VA = "0x181EE0870")]
    public void GenerateLods(int roadI, Color32[] oldColors)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005531 token=0x6005531 RVA=0x1EE0870");
    }

    [Token(Token = "0x6005532")]
    [Address(RVA = "0x1EE19B0", Offset = "0x1EE03B0", VA = "0x181EE19B0")]
    private Color32[] GetColors(int roadI)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005532 token=0x6005532 RVA=0x1EE19B0");
    }

    [Token(Token = "0x6005533")]
    [Address(RVA = "0x1EE1A60", Offset = "0x1EE0460", VA = "0x181EE1A60")]
    private void GetColors(int roadI, Color32[] colors, ref int i)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005533 token=0x6005533 RVA=0x1EE1A60");
    }

    [Token(Token = "0x6005534")]
    [Address(RVA = "0x1EE1E30", Offset = "0x1EE0830", VA = "0x181EE1E30")]
    public Color32[] GetColors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005534 token=0x6005534 RVA=0x1EE1E30");
    }

    [Token(Token = "0x6005535")]
    [Address(RVA = "0x1EE1F40", Offset = "0x1EE0940", VA = "0x181EE1F40")]
    public void SetCullingRate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005535 token=0x6005535 RVA=0x1EE1F40");
    }

    [Token(Token = "0x6005536")]
    [Address(RVA = "0x1EE22B0", Offset = "0x1EE0CB0", VA = "0x181EE22B0")]
    public Vector3 FixOnGround(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005536 token=0x6005536 RVA=0x1EE22B0");
    }

    [Token(Token = "0x6005537")]
    [Address(RVA = "0x1EE2630", Offset = "0x1EE1030", VA = "0x181EE2630")]
    public Vector3[] GetPoints(Road road)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005537 token=0x6005537 RVA=0x1EE2630");
    }

    [Token(Token = "0x6005538")]
    [Address(RVA = "0x1EE2AA0", Offset = "0x1EE14A0", VA = "0x181EE2AA0")]
    public Vector3[] GetPointsHeld(Road road)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005538 token=0x6005538 RVA=0x1EE2AA0");
    }

    [Token(Token = "0x6005539")]
    [Address(RVA = "0x1EE2E80", Offset = "0x1EE1880", VA = "0x181EE2E80")]
    public float[] GetVals(Road road)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005539 token=0x6005539 RVA=0x1EE2E80");
    }

    [Token(Token = "0x600553A")]
    [Address(RVA = "0x1EE2FD0", Offset = "0x1EE19D0", VA = "0x181EE2FD0")]
    public static Vector3[] GetPoints(Vector3 p0, Vector3 p1, Vector3 n0, Vector3 n1, int parts)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600553A token=0x600553A RVA=0x1EE2FD0");
    }

    [Token(Token = "0x600553B")]
    [Address(RVA = "0x1EE32B0", Offset = "0x1EE1CB0", VA = "0x181EE32B0")]
    private static Vector3[] Optimize(Vector3[] points, float error, int maxOptimization)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600553B token=0x600553B RVA=0x1EE32B0");
    }

    [Token(Token = "0x600553C")]
    [Address(RVA = "0x1EE33F0", Offset = "0x1EE1DF0", VA = "0x181EE33F0")]
    private static void Optimize(LinkedList<Vector3> points, float error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600553C token=0x600553C RVA=0x1EE33F0");
    }

    [Token(Token = "0x600553D")]
    [Address(RVA = "0x1EE37D0", Offset = "0x1EE21D0", VA = "0x181EE37D0")]
    private static void Optimize(ref Vector3[] points, ref float[] vals, float error, int maxOptimization)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600553D token=0x600553D RVA=0x1EE37D0");
    }

    [Token(Token = "0x600553E")]
    [Address(RVA = "0x1EE3BA0", Offset = "0x1EE25A0", VA = "0x181EE3BA0")]
    private static void Optimize(Vector3[] points, LinkedList<int> indices, float error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600553E token=0x600553E RVA=0x1EE3BA0");
    }

    [Token(Token = "0x600553F")]
    [Address(RVA = "0x1EE3FE0", Offset = "0x1EE29E0", VA = "0x181EE3FE0")]
    public static Vector3 GetCurve(float t, Vector3 p0, Vector3 n0, Vector3 n1, Vector3 p1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600553F token=0x600553F RVA=0x1EE3FE0");
    }

    [Token(Token = "0x6005540")]
    [Address(RVA = "0x1EE3FE0", Offset = "0x1EE29E0", VA = "0x181EE3FE0")]
    private static Vector3 Hermite(float t, Vector3 p0, Vector3 m0, Vector3 m1, Vector3 p1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005540 token=0x6005540 RVA=0x1EE3FE0");
    }

    [Token(Token = "0x6005541")]
    [Address(RVA = "0x1EE4170", Offset = "0x1EE2B70", VA = "0x181EE4170")]
    public static Point[] GeneratePoints(Vector3[] positions, bool calcDistances = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005541 token=0x6005541 RVA=0x1EE4170");
    }

    [Token(Token = "0x6005542")]
    [Address(RVA = "0x1EE4850", Offset = "0x1EE3250", VA = "0x181EE4850")]
    public static Vector3 CrossUp(Vector3 lhs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005542 token=0x6005542 RVA=0x1EE4850");
    }

    [Token(Token = "0x6005543")]
    [Address(RVA = "0x1EE4870", Offset = "0x1EE3270", VA = "0x181EE4870")]
    public static void DropChilds(Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005543 token=0x6005543 RVA=0x1EE4870");
    }

    [Token(Token = "0x6005544")]
    [Address(RVA = "0x1EE4DC0", Offset = "0x1EE37C0", VA = "0x181EE4DC0")]
    private void DropCurrentChilds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005544 token=0x6005544 RVA=0x1EE4DC0");
    }

    [Token(Token = "0x6005545")]
    [Address(RVA = "0x1EE54D0", Offset = "0x1EE3ED0", VA = "0x181EE54D0")]
    private bool CheckZFighting(MeshRenderer lodMeshRenderer, Material lodMeshMaterial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005545 token=0x6005545 RVA=0x1EE54D0");
    }

    [Token(Token = "0x6005546")]
    [Address(RVA = "0x1EE5A90", Offset = "0x1EE4490", VA = "0x181EE5A90")]
    public RoadSplineGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005546 token=0x6005546 RVA=0x1EE5A90");
    }
}
