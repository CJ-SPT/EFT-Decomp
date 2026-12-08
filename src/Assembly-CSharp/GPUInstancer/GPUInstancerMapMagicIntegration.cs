// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001379")]
[ExecuteInEditMode]
public class GPUInstancerMapMagicIntegration : MonoBehaviour
{
    [Token(Token = "0x4007772")]
    [FieldOffset(Offset = "0x20")]
    public List<GPUInstancerPrototype> detailPrototypes;

    [Token(Token = "0x4007773")]
    [FieldOffset(Offset = "0x28")]
    public List<GPUInstancerPrototype> treePrototypes;

    [Token(Token = "0x4007774")]
    [FieldOffset(Offset = "0x30")]
    public List<GPUInstancerPrototype> prefabPrototypes;

    [Token(Token = "0x4007775")]
    [FieldOffset(Offset = "0x38")]
    public GPUInstancerTerrainSettings terrainSettings;

    [Token(Token = "0x4007776")]
    [FieldOffset(Offset = "0x40")]
    public bool importDetails;

    [Token(Token = "0x4007777")]
    [FieldOffset(Offset = "0x41")]
    public bool importTrees;

    [Token(Token = "0x4007778")]
    [FieldOffset(Offset = "0x42")]
    public bool importObjects;

    [Token(Token = "0x4007779")]
    [FieldOffset(Offset = "0x43")]
    private bool _selectAllPrefabs;

    [Token(Token = "0x400777A")]
    [FieldOffset(Offset = "0x44")]
    public bool isOpticCamera;

    [Token(Token = "0x400777B")]
    [FieldOffset(Offset = "0x48")]
    public GPUInstancerCameraData cameraData;

    [Token(Token = "0x400777C")]
    [FieldOffset(Offset = "0x50")]
    public bool isFrustumCulling;

    [Token(Token = "0x400777D")]
    [FieldOffset(Offset = "0x51")]
    public bool isOcclusionCulling;

    [Token(Token = "0x400777E")]
    [FieldOffset(Offset = "0x54")]
    public float minCullingDistance;

    [Token(Token = "0x400777F")]
    [FieldOffset(Offset = "0x58")]
    public int detailLayer;

    [Token(Token = "0x4007780")]
    [FieldOffset(Offset = "0x5C")]
    public bool detailRunInThreads;

    [Token(Token = "0x4007781")]
    [FieldOffset(Offset = "0x5D")]
    public bool useSinglePrefabManager;

    [Token(Token = "0x4007782")]
    [FieldOffset(Offset = "0x5E")]
    public bool disableMeshRenderers;

    [Token(Token = "0x4007783")]
    [FieldOffset(Offset = "0x5F")]
    public bool prefabRunInThreads;

    [Token(Token = "0x4007784")]
    [FieldOffset(Offset = "0x60")]
    public List<DetailPrototype> terrainDetailPrototypes;

    [Token(Token = "0x4007785")]
    [FieldOffset(Offset = "0x68")]
    public List<TreePrototype> terrainTreePrototypes;

    [Token(Token = "0x4007786")]
    [FieldOffset(Offset = "0x70")]
    public List<GameObject> prefabs;

    [Token(Token = "0x4007787")]
    [FieldOffset(Offset = "0x78")]
    public List<GameObject> selectedPrefabs;

    [Token(Token = "0x4007788")]
    [FieldOffset(Offset = "0x80")]
    public GPUInstancerPrefabManager prefabManagerInstance;

    [Token(Token = "0x6007E3F")]
    [Address(RVA = "0x2304630", Offset = "0x2303030", VA = "0x182304630")]
    public void SetCamera(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E3F token=0x6007E3F RVA=0x2304630");
    }

    [Token(Token = "0x6007E40")]
    [Address(RVA = "0x23046B0", Offset = "0x23030B0", VA = "0x1823046B0")]
    public GPUInstancerMapMagicIntegration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E40 token=0x6007E40 RVA=0x23046B0");
    }
}
