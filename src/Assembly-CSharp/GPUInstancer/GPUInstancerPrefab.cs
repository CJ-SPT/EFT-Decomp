// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001360")]
public class GPUInstancerPrefab : MonoBehaviour
{
    [Token(Token = "0x4007714")]
    [FieldOffset(Offset = "0x20")]
    [HideInInspector]
    public GPUInstancerPrefabPrototype prefabPrototype;

    [Token(Token = "0x4007715")]
    [FieldOffset(Offset = "0x28")]
    [HideInInspector]
    public int gpuInstancerID;

    [Token(Token = "0x4007716")]
    [FieldOffset(Offset = "0x2C")]
    [HideInInspector]
    public PrefabInstancingState state;

    [Token(Token = "0x4007717")]
    [FieldOffset(Offset = "0x30")]
    public Dictionary<string, object> variationDataList;

    [Token(Token = "0x4007718")]
    [FieldOffset(Offset = "0x38")]
    private bool _isTransformSet;

    [Token(Token = "0x4007719")]
    [FieldOffset(Offset = "0x40")]
    private Transform _instanceTransform;

    [Token(Token = "0x400771A")]
    [FieldOffset(Offset = "0x48")]
    private bool _isMatrixSet;

    [Token(Token = "0x400771B")]
    [FieldOffset(Offset = "0x4C")]
    private Matrix4x4 _localToWorldMatrix;

    [Token(Token = "0x6007DC0")]
    public void AddVariation<T>(string bufferName, T value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DC0 token=0x6007DC0 RVA=unavailable");
    }

    [Token(Token = "0x6007DC1")]
    [Address(RVA = "0x22F3DF0", Offset = "0x22F27F0", VA = "0x1822F3DF0")]
    public Transform GetInstanceTransform(bool forceNew = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DC1 token=0x6007DC1 RVA=0x22F3DF0");
    }

    [Token(Token = "0x6007DC2")]
    [Address(RVA = "0x22F3E90", Offset = "0x22F2890", VA = "0x1822F3E90")]
    public Matrix4x4 GetLocalToWorldMatrix(bool forceNew = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DC2 token=0x6007DC2 RVA=0x22F3E90");
    }

    [Token(Token = "0x6007DC3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public virtual void SetupPrefabInstance(GPUInstancerRuntimeData runtimeData, bool forceNew = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DC3 token=0x6007DC3 RVA=0x6C2000");
    }

    [Token(Token = "0x6007DC4")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public GPUInstancerPrefab()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007DC4 token=0x6007DC4 RVA=0x6C3700");
    }
}
