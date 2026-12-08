// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x200136F")]
public interface IPrefabVariationData
{
    [Token(Token = "0x6007E0F")]
    void InitializeBufferAndArray(int count, bool setDefaults = true);

    [Token(Token = "0x6007E10")]
    void SetInstanceData(GPUInstancerPrefab prefabInstance);

    [Token(Token = "0x6007E11")]
    void SetBufferData(int managedBufferStartIndex, int computeBufferStartIndex, int count);

    [Token(Token = "0x6007E12")]
    void SetVariation(MaterialPropertyBlock mpb);

    [Token(Token = "0x6007E13")]
    void SetNewBufferSize(int newCount);

    [Token(Token = "0x6007E14")]
    GPUInstancerPrefabPrototype GetPrototype();

    [Token(Token = "0x6007E15")]
    string GetBufferName();

    [Token(Token = "0x6007E16")]
    void ReleaseBuffer();
}
