// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001370")]
public class PrefabVariationData<T> : IPrefabVariationData
{
    [Token(Token = "0x4007744")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public GPUInstancerPrefabPrototype prototype;

    [Token(Token = "0x4007745")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public string bufferName;

    [Token(Token = "0x4007746")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public ComputeBuffer variationBuffer;

    [Token(Token = "0x4007747")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public T[] dataArray;

    [Token(Token = "0x4007748")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public T defaultValue;

    [Token(Token = "0x6007E17")]
    public PrefabVariationData(GPUInstancerPrefabPrototype prototype, string bufferName, [Optional] T defaultValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E17 token=0x6007E17 RVA=unavailable");
    }

    [Token(Token = "0x6007E18")]
    public void InitializeBufferAndArray(int count, bool setDefaults = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E18 token=0x6007E18 RVA=unavailable");
    }

    [Token(Token = "0x6007E19")]
    public void SetArrayAndInitializeBuffer(T[] dataArray)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E19 token=0x6007E19 RVA=unavailable");
    }

    [Token(Token = "0x6007E1A")]
    public void SetInstanceData(GPUInstancerPrefab prefabInstance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E1A token=0x6007E1A RVA=unavailable");
    }

    [Token(Token = "0x6007E1B")]
    public void SetBufferData(int managedBufferStartIndex, int computeBufferStartIndex, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E1B token=0x6007E1B RVA=unavailable");
    }

    [Token(Token = "0x6007E1C")]
    public void SetVariation(MaterialPropertyBlock mpb)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E1C token=0x6007E1C RVA=unavailable");
    }

    [Token(Token = "0x6007E1D")]
    public void SetNewBufferSize(int newCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E1D token=0x6007E1D RVA=unavailable");
    }

    [Token(Token = "0x6007E1E")]
    public GPUInstancerPrefabPrototype GetPrototype()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E1E token=0x6007E1E RVA=unavailable");
    }

    [Token(Token = "0x6007E1F")]
    public string GetBufferName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E1F token=0x6007E1F RVA=unavailable");
    }

    [Token(Token = "0x6007E20")]
    public void ReleaseBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007E20 token=0x6007E20 RVA=unavailable");
    }
}
