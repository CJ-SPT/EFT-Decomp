// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace WindowsManagerUtilities;

[Token(Token = "0x2000F23")]
[CreateAssetMenu(menuName = "Windows Manager/Scene Data Container")]
internal class SceneDataContainer : ScriptableObject
{
    [Token(Token = "0x4005E2F")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    public List<int> _verticesInstances;

    [Token(Token = "0x4005E30")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    public List<int> _verticesLocalOffsets;

    [Token(Token = "0x4005E31")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    public List<MeshOffsets> _meshesOffsetsList;

    [Token(Token = "0x4005E32")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    public List<int> _meshesVerticesCount;

    [Token(Token = "0x4005E33")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    public List<int> _instanceIdToStartVertexId;

    [Token(Token = "0x6006691")]
    [Address(RVA = "0x20C6A90", Offset = "0x20C5490", VA = "0x1820C6A90")]
    public SceneDataContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006691 token=0x6006691 RVA=0x20C6A90");
    }
}
