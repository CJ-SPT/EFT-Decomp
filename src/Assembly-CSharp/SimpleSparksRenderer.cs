// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E1A")]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class SimpleSparksRenderer : MonoBehaviour
{
    [Token(Token = "0x40055F2")]
    [FieldOffset(Offset = "0x20")]
    public int Segments;

    [Token(Token = "0x40055F3")]
    [FieldOffset(Offset = "0x24")]
    public int Count;

    [Token(Token = "0x40055F4")]
    [FieldOffset(Offset = "0x28")]
    private Vector3[] _vertices;

    [Token(Token = "0x40055F5")]
    [FieldOffset(Offset = "0x30")]
    private Vector3[] _normals;

    [Token(Token = "0x40055F6")]
    [FieldOffset(Offset = "0x38")]
    private Vector4[] _tangents;

    [Token(Token = "0x40055F7")]
    [FieldOffset(Offset = "0x40")]
    private Color32[] _colors;

    [Token(Token = "0x40055F8")]
    [FieldOffset(Offset = "0x48")]
    private Mesh _mesh;

    [Token(Token = "0x40055F9")]
    [FieldOffset(Offset = "0x50")]
    private Bounds _bounds;

    [Token(Token = "0x40055FA")]
    [FieldOffset(Offset = "0x68")]
    private bool _needToUpdate;

    [Token(Token = "0x40055FB")]
    [FieldOffset(Offset = "0x6C")]
    private int _lastPos;

    [Token(Token = "0x40055FC")]
    [FieldOffset(Offset = "0x70")]
    private float _lastFrameTime;

    [Token(Token = "0x40055FD")]
    [FieldOffset(Offset = "0x78")]
    private Renderer _renderer;

    [Token(Token = "0x40055FE")]
    [FieldOffset(Offset = "0x80")]
    private MaterialPropertyBlock _materialPropertyBlock;

    [Token(Token = "0x40055FF")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _mainTime;

    [Token(Token = "0x4005600")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _lastMainTime;

    [Token(Token = "0x6005FE6")]
    [Address(RVA = "0x200B420", Offset = "0x2009E20", VA = "0x18200B420")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FE6 token=0x6005FE6 RVA=0x200B420");
    }

    [Token(Token = "0x6005FE7")]
    [Address(RVA = "0x200B4B0", Offset = "0x2009EB0", VA = "0x18200B4B0")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FE7 token=0x6005FE7 RVA=0x200B4B0");
    }

    [Token(Token = "0x6005FE8")]
    [Address(RVA = "0x200BF40", Offset = "0x200A940", VA = "0x18200BF40")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FE8 token=0x6005FE8 RVA=0x200BF40");
    }

    [Token(Token = "0x6005FE9")]
    [Address(RVA = "0x200C070", Offset = "0x200AA70", VA = "0x18200C070")]
    public void Fill(int pos, Vector2[] uv0, Vector2[] uv1, int[] triangles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FE9 token=0x6005FE9 RVA=0x200C070");
    }

    [Token(Token = "0x6005FEA")]
    [Address(RVA = "0x200C360", Offset = "0x200AD60", VA = "0x18200C360")]
    public void EmitSeg(
        Vector3 position,
        Vector3 velocity,
        float time,
        float gravity,
        float drag,
        float lifeTime,
        byte emission = 255,
        byte size = 255,
        byte turbulence = 255,
        byte frequency = 255
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FEA token=0x6005FEA RVA=0x200C360");
    }

    [Token(Token = "0x6005FEB")]
    [Address(RVA = "0x200C620", Offset = "0x200B020", VA = "0x18200C620")]
    public static void ExpandBoundsFast(ref Bounds bounds, Vector3 position, float size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FEB token=0x6005FEB RVA=0x200C620");
    }

    [Token(Token = "0x6005FEC")]
    [Address(RVA = "0x200C6D0", Offset = "0x200B0D0", VA = "0x18200C6D0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FEC token=0x6005FEC RVA=0x200C6D0");
    }

    [Token(Token = "0x6005FED")]
    [Address(RVA = "0x200C860", Offset = "0x200B260", VA = "0x18200C860")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FED token=0x6005FED RVA=0x200C860");
    }

    [Token(Token = "0x6005FEE")]
    [Address(RVA = "0x200CB10", Offset = "0x200B510", VA = "0x18200CB10")]
    public SimpleSparksRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FEE token=0x6005FEE RVA=0x200CB10");
    }

    [Token(Token = "0x6005FEF")]
    [Address(RVA = "0x200CB60", Offset = "0x200B560", VA = "0x18200CB60")]
    static SimpleSparksRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FEF token=0x6005FEF RVA=0x200CB60");
    }
}
