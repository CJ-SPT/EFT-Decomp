// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.VolumetricsStructure;

[Token(Token = "0x2000125")]
public class VolumetricLightRenderer : IFeatureRenderer
{
    [Token(Token = "0x400090E")]
    private const int InitialGpuCapacity = 32;

    [Token(Token = "0x400090F")]
    [FieldOffset(Offset = "0x10")]
    private readonly VolumetricLighting _feature;

    [Token(Token = "0x4000910")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x4000911")]
    [FieldOffset(Offset = "0x20")]
    private readonly VolumetricLightingProfile _profile;

    [Token(Token = "0x4000912")]
    [FieldOffset(Offset = "0x28")]
    private readonly List<Material> _batchMaterials;

    [Token(Token = "0x4000913")]
    [FieldOffset(Offset = "0x30")]
    private readonly MaterialPropertyBlock _drawProperties;

    [Token(Token = "0x4000914")]
    [FieldOffset(Offset = "0x38")]
    private NativeArray<VolumetricGpuData> _sortedLights;

    [Token(Token = "0x4000915")]
    [FieldOffset(Offset = "0x48")]
    private NativeArray<int> _slotOffsets;

    [Token(Token = "0x4000916")]
    [FieldOffset(Offset = "0x58")]
    private NativeArray<int> _slotCounts;

    [Token(Token = "0x4000917")]
    [FieldOffset(Offset = "0x68")]
    private GraphicsBuffer _lightBuffer;

    [Token(Token = "0x4000918")]
    [FieldOffset(Offset = "0x70")]
    private readonly CommandBuffer _preLightPass;

    [Token(Token = "0x4000919")]
    [FieldOffset(Offset = "0x78")]
    private readonly CommandBuffer _postRenderPass;

    [Token(Token = "0x400091A")]
    [FieldOffset(Offset = "0x80")]
    private readonly Material _blitAddMaterial;

    [Token(Token = "0x400091B")]
    [FieldOffset(Offset = "0x88")]
    private readonly Material _bilateralBlurMaterial;

    [Token(Token = "0x400091C")]
    [FieldOffset(Offset = "0x90")]
    private RenderTexture _volumeLightTexture;

    [Token(Token = "0x400091D")]
    [FieldOffset(Offset = "0x98")]
    private RenderTexture _halfVolumeLightTexture;

    [Token(Token = "0x400091E")]
    [FieldOffset(Offset = "0xA0")]
    private RenderTexture _quarterVolumeLightTexture;

    [Token(Token = "0x400091F")]
    [FieldOffset(Offset = "0xA8")]
    private RenderTexture _halfDepthBuffer;

    [Token(Token = "0x4000920")]
    [FieldOffset(Offset = "0xB0")]
    private RenderTexture _quarterDepthBuffer;

    [Token(Token = "0x4000921")]
    [FieldOffset(Offset = "0xB8")]
    private VolumetricResolution _resolution;

    [Token(Token = "0x4000922")]
    [FieldOffset(Offset = "0xBC")]
    private bool _buffersAttached;

    [Token(Token = "0x4000923")]
    [FieldOffset(Offset = "0xBD")]
    private bool _texturesDirty;

    [Token(Token = "0x17000358")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x60007D0")]
        [Address(RVA = "0x4AD4610", Offset = "0x4AD3010", VA = "0x184AD4610", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007D0 token=0x60007D0 RVA=0x4AD4610"); }
    }

    [Token(Token = "0x17000359")]
    private RenderTexture GetVolumeLightDepthBuffer
    {
        [Token(Token = "0x60007D1")]
        [Address(RVA = "0x4AD4630", Offset = "0x4AD3030", VA = "0x184AD4630")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007D1 token=0x60007D1 RVA=0x4AD4630"); }
    }

    [Token(Token = "0x60007D2")]
    [Address(RVA = "0x4AD4660", Offset = "0x4AD3060", VA = "0x184AD4660")]
    public VolumetricLightRenderer(VolumetricLighting feature, VolumetricLightingProfile profile, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007D2 token=0x60007D2 RVA=0x4AD4660");
    }

    [Token(Token = "0x60007D3")]
    [Address(RVA = "0x4AD4E90", Offset = "0x4AD3890", VA = "0x184AD4E90", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007D3 token=0x60007D3 RVA=0x4AD4E90");
    }

    [Token(Token = "0x60007D4")]
    [Address(RVA = "0x4AD54A0", Offset = "0x4AD3EA0", VA = "0x184AD54A0", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007D4 token=0x60007D4 RVA=0x4AD54A0");
    }

    [Token(Token = "0x60007D5")]
    [Address(RVA = "0x4AD54E0", Offset = "0x4AD3EE0", VA = "0x184AD54E0", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007D5 token=0x60007D5 RVA=0x4AD54E0");
    }

    [Token(Token = "0x60007D6")]
    [Address(RVA = "0x4AD5560", Offset = "0x4AD3F60", VA = "0x184AD5560")]
    private void Record()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007D6 token=0x60007D6 RVA=0x4AD5560");
    }

    [Token(Token = "0x60007D7")]
    [Address(RVA = "0x4AD55C0", Offset = "0x4AD3FC0", VA = "0x184AD55C0")]
    private void RenderLights()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007D7 token=0x60007D7 RVA=0x4AD55C0");
    }

    [Token(Token = "0x60007D8")]
    [Address(RVA = "0x4AD61C0", Offset = "0x4AD4BC0", VA = "0x184AD61C0")]
    private void Draw(Mesh mesh, Material material, int pass, int slot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007D8 token=0x60007D8 RVA=0x4AD61C0");
    }

    [Token(Token = "0x60007D9")]
    [Address(RVA = "0x4AD6390", Offset = "0x4AD4D90", VA = "0x184AD6390")]
    private void EnsureCpuCapacity(int lightCount, int slotCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007D9 token=0x60007D9 RVA=0x4AD6390");
    }

    [Token(Token = "0x60007DA")]
    private static void EnsureArray<T>(ref NativeArray<T> array, int length)
        where T : struct
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007DA token=0x60007DA RVA=unavailable");
    }

    [Token(Token = "0x60007DB")]
    [Address(RVA = "0x4AD6420", Offset = "0x4AD4E20", VA = "0x184AD6420")]
    private void EnsureGpuCapacity(int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007DB token=0x60007DB RVA=0x4AD6420");
    }

    [Token(Token = "0x60007DC")]
    [Address(RVA = "0x4AD65E0", Offset = "0x4AD4FE0", VA = "0x184AD65E0")]
    private void EnsureMaterials(VolumetricBatchCollection batches)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007DC token=0x60007DC RVA=0x4AD65E0");
    }

    [Token(Token = "0x60007DD")]
    [Address(RVA = "0x4AD6790", Offset = "0x4AD5190", VA = "0x184AD6790")]
    private Material CreateBatchMaterial(VolumetricBatchKey key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007DD token=0x60007DD RVA=0x4AD6790");
    }

    [Token(Token = "0x60007DE")]
    [Address(RVA = "0x4AD6B70", Offset = "0x4AD5570", VA = "0x184AD6B70")]
    private void InitPrePass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007DE token=0x60007DE RVA=0x4AD6B70");
    }

    [Token(Token = "0x60007DF")]
    [Address(RVA = "0x4AD6F60", Offset = "0x4AD5960", VA = "0x184AD6F60")]
    private void InitPostRenderPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007DF token=0x60007DF RVA=0x4AD6F60");
    }

    [Token(Token = "0x60007E0")]
    [Address(RVA = "0x4AD7DE0", Offset = "0x4AD67E0", VA = "0x184AD7DE0")]
    private void CreateTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007E0 token=0x60007E0 RVA=0x4AD7DE0");
    }

    [Token(Token = "0x60007E1")]
    [Address(RVA = "0x4AD8380", Offset = "0x4AD6D80", VA = "0x184AD8380")]
    private void UpdateMaterialParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007E1 token=0x60007E1 RVA=0x4AD8380");
    }

    [Token(Token = "0x60007E2")]
    [Address(RVA = "0x4AD8600", Offset = "0x4AD7000", VA = "0x184AD8600")]
    private void OnResolutionChanged(VolumetricResolution resolution)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007E2 token=0x60007E2 RVA=0x4AD8600");
    }

    [Token(Token = "0x60007E3")]
    [Address(RVA = "0x4AD8610", Offset = "0x4AD7010", VA = "0x184AD8610")]
    private void OnEnabledChanged(bool isEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007E3 token=0x60007E3 RVA=0x4AD8610");
    }

    [Token(Token = "0x60007E4")]
    [Address(RVA = "0x4AD8740", Offset = "0x4AD7140", VA = "0x184AD8740")]
    private void SetBuffers(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007E4 token=0x60007E4 RVA=0x4AD8740");
    }

    [Token(Token = "0x60007E5")]
    [Address(RVA = "0x4AD8810", Offset = "0x4AD7210", VA = "0x184AD8810")]
    private void RecreateTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007E5 token=0x60007E5 RVA=0x4AD8810");
    }

    [Token(Token = "0x60007E6")]
    [Address(RVA = "0x4AD8840", Offset = "0x4AD7240", VA = "0x184AD8840")]
    private void ReleaseTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007E6 token=0x60007E6 RVA=0x4AD8840");
    }
}
