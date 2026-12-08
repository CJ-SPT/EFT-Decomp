// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EC1")]
public class HairRenderer : MonoBehaviour
{
    [Token(Token = "0x2000EC2")]
    public enum DebugMode
    {
        [Token(Token = "0x4005BA6")]
        DBG_NONE,

        [Token(Token = "0x4005BA7")]
        DBG_OCCLUSION,

        [Token(Token = "0x4005BA8")]
        DBG_GRAYMASK,

        [Token(Token = "0x4005BA9")]
        DBG_MASKEDALBEDO,

        [Token(Token = "0x4005BAA")]
        DBG_SPECULAR,

        [Token(Token = "0x4005BAB")]
        DBG_LIGHTING,

        [Token(Token = "0x4005BAC")]
        DBG_FLOW,
    }

    [Token(Token = "0x2000EC3")]
    public enum Mode
    {
        [Token(Token = "0x4005BAE")]
        Original,

        [Token(Token = "0x4005BAF")]
        StaticHeightBased,

        [Token(Token = "0x4005BB0")]
        DynamicRadialDistance,
    }

    [Token(Token = "0x2000EC4")]
    private class MeshSorter
    {
        [Token(Token = "0x2000EC5")]
        private class Triangle
        {
            [Token(Token = "0x4005BB8")]
            [FieldOffset(Offset = "0x10")]
            public int i0;

            [Token(Token = "0x4005BB9")]
            [FieldOffset(Offset = "0x14")]
            public int i1;

            [Token(Token = "0x4005BBA")]
            [FieldOffset(Offset = "0x18")]
            public int i2;

            [Token(Token = "0x600644E")]
            [Address(RVA = "0x1CCB8A0", Offset = "0x1CCA2A0", VA = "0x181CCB8A0")]
            public Triangle(int i0, int i1, int i2)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600644E token=0x600644E RVA=0x1CCB8A0");
            }
        }

        [Token(Token = "0x2000EC6")]
        private class Patch
        {
            [Token(Token = "0x4005BBB")]
            [FieldOffset(Offset = "0x10")]
            public MeshSorter owner;

            [Token(Token = "0x4005BBC")]
            [FieldOffset(Offset = "0x18")]
            public HashSet<int> indices;

            [Token(Token = "0x4005BBD")]
            [FieldOffset(Offset = "0x20")]
            public HashSet<Triangle> triangles;

            [Token(Token = "0x600644F")]
            [Address(RVA = "0x2080C90", Offset = "0x207F690", VA = "0x182080C90")]
            public Patch(MeshSorter owner, Triangle t)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600644F token=0x600644F RVA=0x2080C90");
            }

            [Token(Token = "0x6006450")]
            [Address(RVA = "0x2080E70", Offset = "0x207F870", VA = "0x182080E70")]
            public bool AddTriangle(Triangle t)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006450 token=0x6006450 RVA=0x2080E70");
            }

            [Token(Token = "0x6006451")]
            [Address(RVA = "0x2080FC0", Offset = "0x207F9C0", VA = "0x182080FC0")]
            public bool Merge(Patch p)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006451 token=0x6006451 RVA=0x2080FC0");
            }
        }

        [Token(Token = "0x2000EC7")]
        private struct SortablePatch
        {
            [Token(Token = "0x4005BBE")]
            [FieldOffset(Offset = "0x0")]
            public Vector3 centroid;

            [Token(Token = "0x4005BBF")]
            [FieldOffset(Offset = "0xC")]
            public float layer;

            [Token(Token = "0x4005BC0")]
            [FieldOffset(Offset = "0x10")]
            public int[] indices;

            [Token(Token = "0x6006452")]
            [Address(RVA = "0x2081570", Offset = "0x207FF70", VA = "0x182081570")]
            public SortablePatch(int[] i, Vector3 c, float l)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006452 token=0x6006452 RVA=0x2081570");
            }
        }

        [Token(Token = "0x4005BB1")]
        [FieldOffset(Offset = "0x10")]
        private Vector3[] vertices;

        [Token(Token = "0x4005BB2")]
        [FieldOffset(Offset = "0x18")]
        private Vector2[] uvs;

        [Token(Token = "0x4005BB3")]
        [FieldOffset(Offset = "0x20")]
        private Color[] colors;

        [Token(Token = "0x4005BB4")]
        [FieldOffset(Offset = "0x28")]
        private SortablePatch[] sortablePatches;

        [Token(Token = "0x4005BB5")]
        [FieldOffset(Offset = "0x30")]
        private uint[] sortingList;

        [Token(Token = "0x4005BB6")]
        [FieldOffset(Offset = "0x38")]
        public Color[] staticPatchColors;

        [Token(Token = "0x4005BB7")]
        [FieldOffset(Offset = "0x40")]
        public int[] staticPatchIndices;

        [Token(Token = "0x600644A")]
        [Address(RVA = "0x207F540", Offset = "0x207DF40", VA = "0x18207F540")]
        public MeshSorter(Vector3[] vertices, Vector2[] uvs, Color[] colors, int[] indices, Transform space, Transform[] spheres)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600644A token=0x600644A RVA=0x207F540");
        }

        [Token(Token = "0x600644B")]
        [Address(RVA = "0x2080550", Offset = "0x207EF50", VA = "0x182080550")]
        private void SetDebugColor(int patchCount, int patchIdx, int offset, int[] indices)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600644B token=0x600644B RVA=0x2080550");
        }

        [Token(Token = "0x600644C")]
        [Address(RVA = "0x20806E0", Offset = "0x207F0E0", VA = "0x1820806E0")]
        public void BuildNormalizedPatches()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600644C token=0x600644C RVA=0x20806E0");
        }

        [Token(Token = "0x600644D")]
        [Address(RVA = "0x2080940", Offset = "0x207F340", VA = "0x182080940")]
        public void SortIndices(Vector3 eye, int[] indices, float distScale)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600644D token=0x600644D RVA=0x2080940");
        }
    }

    [Token(Token = "0x4005B8D")]
    [FieldOffset(Offset = "0x20")]
    public Renderer sourceRenderer;

    [Token(Token = "0x4005B8E")]
    [FieldOffset(Offset = "0x28")]
    public Mode mode;

    [Token(Token = "0x4005B8F")]
    [FieldOffset(Offset = "0x2C")]
    public bool useOpaquePass;

    [Token(Token = "0x4005B90")]
    [FieldOffset(Offset = "0x30")]
    public float opaqueAlphaRef;

    [Token(Token = "0x4005B91")]
    [FieldOffset(Offset = "0x34")]
    public bool frontWriteDepth;

    [Token(Token = "0x4005B92")]
    [FieldOffset(Offset = "0x38")]
    public float frontBackAlphaRef;

    [Token(Token = "0x4005B93")]
    [FieldOffset(Offset = "0x3C")]
    public DebugMode debugMode;

    [Token(Token = "0x4005B94")]
    [FieldOffset(Offset = "0x40")]
    [HideInInspector]
    public Transform[] headSpheres;

    [Token(Token = "0x4005B95")]
    [FieldOffset(Offset = "0x48")]
    [HideInInspector]
    public Transform headShell;

    [Token(Token = "0x4005B96")]
    [FieldOffset(Offset = "0x50")]
    [HideInInspector]
    public float sortDistanceScale;

    [Token(Token = "0x4005B97")]
    [FieldOffset(Offset = "0x58")]
    private Mesh m_sourceMesh;

    [Token(Token = "0x4005B98")]
    [FieldOffset(Offset = "0x60")]
    private Mesh m_sortedMesh;

    [Token(Token = "0x4005B99")]
    [FieldOffset(Offset = "0x68")]
    private int[] m_sortedIndices;

    [Token(Token = "0x4005B9A")]
    [FieldOffset(Offset = "0x70")]
    private MeshFilter m_meshFilter;

    [Token(Token = "0x4005B9B")]
    [FieldOffset(Offset = "0x78")]
    private MeshSorter m_meshSorter;

    [Token(Token = "0x4005B9C")]
    [FieldOffset(Offset = "0x80")]
    private Material m_materialOpaque;

    [Token(Token = "0x4005B9D")]
    [FieldOffset(Offset = "0x88")]
    private Material m_materialBack;

    [Token(Token = "0x4005B9E")]
    [FieldOffset(Offset = "0x90")]
    private Material m_materialFront;

    [Token(Token = "0x4005B9F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _srcBlend;

    [Token(Token = "0x4005BA0")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _dstBlend;

    [Token(Token = "0x4005BA1")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _zWrite;

    [Token(Token = "0x4005BA2")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _zTest;

    [Token(Token = "0x4005BA3")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _cull;

    [Token(Token = "0x4005BA4")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _cutoff;

    [Token(Token = "0x600643F")]
    [Address(RVA = "0x207CC80", Offset = "0x207B680", VA = "0x18207CC80")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600643F token=0x600643F RVA=0x207CC80");
    }

    [Token(Token = "0x6006440")]
    [Address(RVA = "0x207D010", Offset = "0x207BA10", VA = "0x18207D010")]
    private void CreateMeshData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006440 token=0x6006440 RVA=0x207D010");
    }

    [Token(Token = "0x6006441")]
    [Address(RVA = "0x207D4F0", Offset = "0x207BEF0", VA = "0x18207D4F0")]
    private void CreateMaterials()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006441 token=0x6006441 RVA=0x207D4F0");
    }

    [Token(Token = "0x6006442")]
    [Address(RVA = "0x207DB60", Offset = "0x207C560", VA = "0x18207DB60")]
    private void UpdateMaterials()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006442 token=0x6006442 RVA=0x207DB60");
    }

    [Token(Token = "0x6006443")]
    [Address(RVA = "0x207DD40", Offset = "0x207C740", VA = "0x18207DD40")]
    private void UpdateKeywords()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006443 token=0x6006443 RVA=0x207DD40");
    }

    [Token(Token = "0x6006444")]
    [Address(RVA = "0x207E060", Offset = "0x207CA60", VA = "0x18207E060")]
    private Material AddChild(Material m)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006444 token=0x6006444 RVA=0x207E060");
    }

    [Token(Token = "0x6006445")]
    [Address(RVA = "0x207E6D0", Offset = "0x207D0D0", VA = "0x18207E6D0")]
    private void SelectMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006445 token=0x6006445 RVA=0x207E6D0");
    }

    [Token(Token = "0x6006446")]
    [Address(RVA = "0x207EC30", Offset = "0x207D630", VA = "0x18207EC30")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006446 token=0x6006446 RVA=0x207EC30");
    }

    [Token(Token = "0x6006447")]
    [Address(RVA = "0x207EDD0", Offset = "0x207D7D0", VA = "0x18207EDD0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006447 token=0x6006447 RVA=0x207EDD0");
    }

    [Token(Token = "0x6006448")]
    [Address(RVA = "0x207F380", Offset = "0x207DD80", VA = "0x18207F380")]
    public HairRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006448 token=0x6006448 RVA=0x207F380");
    }

    [Token(Token = "0x6006449")]
    [Address(RVA = "0x207F3F0", Offset = "0x207DDF0", VA = "0x18207F3F0")]
    static HairRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006449 token=0x6006449 RVA=0x207F3F0");
    }
}
