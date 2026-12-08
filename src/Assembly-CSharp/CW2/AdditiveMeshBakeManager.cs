// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace CW2;

[Token(Token = "0x200101C")]
public static class AdditiveMeshBakeManager
{
    [Token(Token = "0x200101D")]
    private class MeshData
    {
        [Token(Token = "0x4006451")]
        [FieldOffset(Offset = "0x10")]
        public Vector3[] Vertices;

        [Token(Token = "0x4006452")]
        [FieldOffset(Offset = "0x18")]
        public Vector2[] Uv;

        [Token(Token = "0x4006453")]
        [FieldOffset(Offset = "0x20")]
        public Vector4[] Tangents;

        [Token(Token = "0x4006454")]
        [FieldOffset(Offset = "0x28")]
        public Vector3[] Normals;

        [Token(Token = "0x4006455")]
        [FieldOffset(Offset = "0x30")]
        public int[] Triangles;

        [Token(Token = "0x6006C04")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public MeshData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C04 token=0x6006C04 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400644F")]
    [FieldOffset(Offset = "0x0")]
    private static Dictionary<Material, Mesh> _meshDict;

    [Token(Token = "0x4006450")]
    [FieldOffset(Offset = "0x8")]
    private static Dictionary<Material, MeshData> _cachedMeshData;

    [Token(Token = "0x6006BFD")]
    [Address(RVA = "0x217B6C0", Offset = "0x217A0C0", VA = "0x18217B6C0")]
    public static void Add(GameObject obj, bool saveCollider, bool dontDesttroyComponents = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BFD token=0x6006BFD RVA=0x217B6C0");
    }

    [Token(Token = "0x6006BFE")]
    [Address(RVA = "0x217BEB0", Offset = "0x217A8B0", VA = "0x18217BEB0")]
    public static void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BFE token=0x6006BFE RVA=0x217BEB0");
    }

    [Token(Token = "0x6006BFF")]
    [Address(RVA = "0x217BF30", Offset = "0x217A930", VA = "0x18217BF30")]
    private static Mesh CreateGameObject(Renderer renderer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006BFF token=0x6006BFF RVA=0x217BF30");
    }

    [Token(Token = "0x6006C00")]
    [Address(RVA = "0x217C320", Offset = "0x217AD20", VA = "0x18217C320")]
    private static void DestroyComponents(GameObject obj, bool saveCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C00 token=0x6006C00 RVA=0x217C320");
    }

    [Token(Token = "0x6006C01")]
    [Address(RVA = "0x217C500", Offset = "0x217AF00", VA = "0x18217C500")]
    private static void DisableGameObject(GameObject obj, bool saveCollider)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C01 token=0x6006C01 RVA=0x217C500");
    }

    [Token(Token = "0x6006C02")]
    [Address(RVA = "0x217C890", Offset = "0x217B290", VA = "0x18217C890")]
    private static void GenerateMesh(Mesh commonMesh, Mesh meshToBake, Matrix4x4 modelMatrix, MeshData meshData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C02 token=0x6006C02 RVA=0x217C890");
    }

    [Token(Token = "0x6006C03")]
    [Address(RVA = "0x217D720", Offset = "0x217C120", VA = "0x18217D720")]
    static AdditiveMeshBakeManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006C03 token=0x6006C03 RVA=0x217D720");
    }
}
