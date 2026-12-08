// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace BSG.Unity.Wires;

[Token(Token = "0x2000004")]
public class SplinePrefabInstantiator : MonoBehaviour
{
    [Serializable]
    [Token(Token = "0x2000005")]
    public class PrefabContainer
    {
        [Token(Token = "0x400001C")]
        [FieldOffset(Offset = "0x10")]
        public GameObject Prefab;

        [Token(Token = "0x400001D")]
        [FieldOffset(Offset = "0x18")]
        [Range(0f, 100f)]
        public float Probability;

        [Token(Token = "0x6000008")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PrefabContainer()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000006")]
    public struct Point
    {
        [Token(Token = "0x400001E")]
        [FieldOffset(Offset = "0x0")]
        public Vector3 Position;

        [Token(Token = "0x400001F")]
        [FieldOffset(Offset = "0xC")]
        public Vector3 Upward;

        [Token(Token = "0x4000020")]
        [FieldOffset(Offset = "0x18")]
        public Vector3 Forward;

        [Token(Token = "0x4000021")]
        [FieldOffset(Offset = "0x24")]
        public float Length;
    }

    [Token(Token = "0x2000007")]
    public enum Flip
    {
        [Token(Token = "0x4000023")]
        None,

        [Token(Token = "0x4000024")]
        Flip180,

        [Token(Token = "0x4000025")]
        Flip90,
    }

    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action m_OnGenerate;

    [Token(Token = "0x4000003")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<Transform, Point, int> m_OnUpdatePoint;

    [Token(Token = "0x4000004")]
    [FieldOffset(Offset = "0x30")]
    public SplinePrefabInstantiator Parent;

    [Token(Token = "0x4000005")]
    [FieldOffset(Offset = "0x38")]
    public Vector3 ShiftRelativeToParent;

    [Token(Token = "0x4000006")]
    [FieldOffset(Offset = "0x48")]
    public PrefabContainer[] Prefabs;

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0x50")]
    public Vector3[] Positins;

    [Token(Token = "0x4000008")]
    [FieldOffset(Offset = "0x58")]
    public Vector3[] Normals;

    [Token(Token = "0x4000009")]
    [FieldOffset(Offset = "0x60")]
    public float DistanceBetweenPoints;

    [Token(Token = "0x400000A")]
    [FieldOffset(Offset = "0x64")]
    public float Shift;

    [Token(Token = "0x400000B")]
    [FieldOffset(Offset = "0x68")]
    public int Parts;

    [Token(Token = "0x400000C")]
    [FieldOffset(Offset = "0x6C")]
    public bool PlaceBetweenPoints;

    [Token(Token = "0x400000D")]
    [FieldOffset(Offset = "0x70")]
    public Vector3 EulerRotation;

    [Token(Token = "0x400000E")]
    [FieldOffset(Offset = "0x7C")]
    public bool HoldSplineRotation;

    [Token(Token = "0x400000F")]
    [FieldOffset(Offset = "0x80")]
    public Vector3 RandomRotationEulers;

    [Token(Token = "0x4000010")]
    [FieldOffset(Offset = "0x8C")]
    public float Scale;

    [Token(Token = "0x4000011")]
    [FieldOffset(Offset = "0x90")]
    public Vector3 RandomScale;

    [Token(Token = "0x4000012")]
    [FieldOffset(Offset = "0x9C")]
    public Flip FlipX;

    [Token(Token = "0x4000013")]
    [FieldOffset(Offset = "0xA0")]
    public Flip FlipY;

    [Token(Token = "0x4000014")]
    [FieldOffset(Offset = "0xA4")]
    public Flip FlipZ;

    [Token(Token = "0x4000015")]
    [FieldOffset(Offset = "0xA8")]
    public bool ProjectOnTerrain;

    [Token(Token = "0x4000016")]
    [FieldOffset(Offset = "0xAC")]
    public LayerMask Layer;

    [Token(Token = "0x4000017")]
    [FieldOffset(Offset = "0xB0")]
    public float CheckRange;

    [Token(Token = "0x4000018")]
    [FieldOffset(Offset = "0xB4")]
    public float TerrainOffset;

    [Token(Token = "0x4000019")]
    [FieldOffset(Offset = "0xB8")]
    protected Vector3 _transformPosition;

    [Token(Token = "0x400001A")]
    [FieldOffset(Offset = "0xC4")]
    protected Vector3 _parentFixPosition;

    [Token(Token = "0x400001B")]
    [FieldOffset(Offset = "0xD0")]
    public Point[] QuantizedPoints;

    [Token(Token = "0x14000001")]
    public event Action OnGenerate
    {
        [Token(Token = "0x6000003")]
        [Address(RVA = "0x2636E50", Offset = "0x2635850", VA = "0x182636E50")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000003 token=0x6000003 RVA=0x2636E50"); }
        [Token(Token = "0x6000004")]
        [Address(RVA = "0x2636F40", Offset = "0x2635940", VA = "0x182636F40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=0x2636F40"); }
    }

    [Token(Token = "0x14000002")]
    public event Action<Transform, Point, int> OnUpdatePoint
    {
        [Token(Token = "0x6000005")]
        [Address(RVA = "0x2637030", Offset = "0x2635A30", VA = "0x182637030")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000005 token=0x6000005 RVA=0x2637030"); }
        [Token(Token = "0x6000006")]
        [Address(RVA = "0x2637140", Offset = "0x2635B40", VA = "0x182637140")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x2637140"); }
    }

    [Token(Token = "0x6000007")]
    [Address(RVA = "0x2637250", Offset = "0x2635C50", VA = "0x182637250")]
    public SplinePrefabInstantiator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x2637250");
    }
}
