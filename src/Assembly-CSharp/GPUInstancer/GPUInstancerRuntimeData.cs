// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001333")]
public class GPUInstancerRuntimeData
{
    [Token(Token = "0x40075D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public GPUInstancerPrototype prototype;

    [Token(Token = "0x40075D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public List<GPUInstancerPrototypeLOD> instanceLODs;

    [Token(Token = "0x40075DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public Bounds instanceBounds;

    [Token(Token = "0x40075DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public float[] lodSizes;

    [Token(Token = "0x40075DC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public float lodBiasApplied;

    [Token(Token = "0x40075DD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [HideInInspector]
    public Matrix4x4[] instanceDataArray;

    [Token(Token = "0x40075DE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public int instanceCount;

    [Token(Token = "0x40075DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    public int bufferSize;

    [Token(Token = "0x40075E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public ComputeBuffer transformationMatrixVisibilityBuffer;

    [Token(Token = "0x40075E1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    public ComputeBuffer argsBuffer;

    [Token(Token = "0x40075E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public ComputeBuffer instanceLODDataBuffer;

    [Token(Token = "0x40075E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public uint[] args;

    [Token(Token = "0x40075E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public bool hasShadowCasterBuffer;

    [Token(Token = "0x40075E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    public Material shadowCasterMaterial;

    [Token(Token = "0x40075E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    public ComputeBuffer shadowArgsBuffer;

    [Token(Token = "0x40075E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    public uint[] shadowArgs;

    [Token(Token = "0x40075E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    public bool transformDataModified;

    [Token(Token = "0x6007C7F")]
    [Address(RVA = "0x229ECE0", Offset = "0x229D6E0", VA = "0x18229ECE0")]
    public GPUInstancerRuntimeData(GPUInstancerPrototype prototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C7F token=0x6007C7F RVA=0x229ECE0");
    }

    [Token(Token = "0x6007C80")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public virtual void InitializeData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C80 token=0x6007C80 RVA=0x6C2000");
    }

    [Token(Token = "0x6007C81")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public virtual void ReleaseBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C81 token=0x6007C81 RVA=0x6C2000");
    }

    [Token(Token = "0x6007C82")]
    [Address(RVA = "0x229EE20", Offset = "0x229D820", VA = "0x18229EE20", Slot = "6")]
    public virtual void AddLodAndRenderer(
        Mesh mesh,
        List<Material> materials,
        MaterialPropertyBlock mpb,
        bool castShadows,
        [Optional] [DefaultParameterValue(-1f)] float lodSize,
        [Optional] MaterialPropertyBlock shadowMPB,
        bool excludeBounds = false,
        int layer = 0
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C82 token=0x6007C82 RVA=0x229EE20");
    }

    [Token(Token = "0x6007C83")]
    [Address(RVA = "0x229EF90", Offset = "0x229D990", VA = "0x18229EF90", Slot = "7")]
    public virtual void AddLod(float screenRelativeTransitionHeight = -1f, bool excludeBounds = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C83 token=0x6007C83 RVA=0x229EF90");
    }

    [Token(Token = "0x6007C84")]
    [Address(RVA = "0x229F3A0", Offset = "0x229DDA0", VA = "0x18229F3A0", Slot = "8")]
    public virtual void AddRenderer(
        int lod,
        Mesh mesh,
        List<Material> materials,
        Matrix4x4 transformOffset,
        MaterialPropertyBlock mpb,
        bool castShadows,
        [Optional] [DefaultParameterValue(0)] int layer,
        [Optional] MaterialPropertyBlock shadowMPB,
        [Optional] Renderer rendererRef
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C84 token=0x6007C84 RVA=0x229F3A0");
    }

    [Token(Token = "0x6007C85")]
    [Address(RVA = "0x229F9E0", Offset = "0x229E3E0", VA = "0x18229F9E0", Slot = "9")]
    public virtual void CalculateBounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C85 token=0x6007C85 RVA=0x229F9E0");
    }

    [Token(Token = "0x6007C86")]
    [Address(RVA = "0x22A00A0", Offset = "0x229EAA0", VA = "0x1822A00A0", Slot = "10")]
    public virtual bool CreateRenderersFromGameObject(GPUInstancerPrototype prototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C86 token=0x6007C86 RVA=0x22A00A0");
    }

    [Token(Token = "0x6007C87")]
    [Address(RVA = "0x22A03A0", Offset = "0x229EDA0", VA = "0x1822A03A0", Slot = "11")]
    public virtual bool GenerateLODsFromLODGroup(GPUInstancerPrototype prototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C87 token=0x6007C87 RVA=0x22A03A0");
    }

    [Token(Token = "0x6007C88")]
    [Address(RVA = "0x22A11F0", Offset = "0x229FBF0", VA = "0x1822A11F0", Slot = "12")]
    public virtual bool CreateRenderersFromMeshRenderers(int lod, GPUInstancerPrototype prototype)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C88 token=0x6007C88 RVA=0x22A11F0");
    }

    [Token(Token = "0x6007C89")]
    [Address(RVA = "0x22A1D60", Offset = "0x22A0760", VA = "0x1822A1D60", Slot = "13")]
    public virtual void GetMeshRenderersOfTransform(Transform objectTransform, List<MeshRenderer> meshRenderers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C89 token=0x6007C89 RVA=0x22A1D60");
    }
}
