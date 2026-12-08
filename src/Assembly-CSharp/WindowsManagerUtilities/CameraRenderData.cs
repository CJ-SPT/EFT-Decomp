// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using GPUInstancer;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace WindowsManagerUtilities;

[Token(Token = "0x2000F24")]
internal class CameraRenderData
{
    [Token(Token = "0x4005E34")]
    [FieldOffset(Offset = "0x10")]
    public CommandBuffer CmdBufCulling;

    [Token(Token = "0x4005E35")]
    [FieldOffset(Offset = "0x18")]
    public CommandBuffer CmdBufAfterTransparent;

    [Token(Token = "0x4005E36")]
    [FieldOffset(Offset = "0x20")]
    public CommandBuffer CmdBufBeforeTransparent;

    [Token(Token = "0x4005E37")]
    [FieldOffset(Offset = "0x28")]
    public ComputeBuffer FrustumPlanes;

    [Token(Token = "0x4005E38")]
    [FieldOffset(Offset = "0x30")]
    public ComputeBuffer FrustumPNFactors;

    [Token(Token = "0x4005E39")]
    [FieldOffset(Offset = "0x38")]
    public ComputeBuffer DrawArgsBufferForeground;

    [Token(Token = "0x4005E3A")]
    [FieldOffset(Offset = "0x40")]
    public ComputeBuffer DrawArgsBufferBackground;

    [Token(Token = "0x4005E3B")]
    [FieldOffset(Offset = "0x48")]
    public ComputeBuffer InstancesIDsAfterFrustumCullingForeground;

    [Token(Token = "0x4005E3C")]
    [FieldOffset(Offset = "0x50")]
    public ComputeBuffer InstancesIDsAfterFrustumCullingBackground;

    [Token(Token = "0x4005E3D")]
    [FieldOffset(Offset = "0x58")]
    public ComputeBuffer InstancesIDsCountForeground;

    [Token(Token = "0x4005E3E")]
    [FieldOffset(Offset = "0x60")]
    public ComputeBuffer InstancesIDsCountBackground;

    [Token(Token = "0x4005E3F")]
    [FieldOffset(Offset = "0x68")]
    public ComputeBuffer OcclusionComputeGroupsCountForegroundBuffer;

    [Token(Token = "0x4005E40")]
    [FieldOffset(Offset = "0x70")]
    public ComputeBuffer OcclusionComputeGroupsCountBackgroundBuffer;

    [Token(Token = "0x4005E41")]
    [FieldOffset(Offset = "0x78")]
    public ComputeBuffer CameraProjViewMatrixBuffer;

    [Token(Token = "0x4005E42")]
    [FieldOffset(Offset = "0x80")]
    public ComputeBuffer CameraParameters;

    [Token(Token = "0x4005E43")]
    [FieldOffset(Offset = "0x88")]
    public ComputeBuffer UnpackedOffsetsBuffer;

    [Token(Token = "0x4005E44")]
    [FieldOffset(Offset = "0x90")]
    public List<Matrix4x4> ProjViewMatrix;

    [Token(Token = "0x4005E45")]
    [FieldOffset(Offset = "0x98")]
    public GPUInstancerHiZOcclusionGenerator HiZGenerator;

    [Token(Token = "0x4005E46")]
    [FieldOffset(Offset = "0xA0")]
    public MBOIT_Scattering MBOITScattering;

    [Token(Token = "0x4005E47")]
    [FieldOffset(Offset = "0xA8")]
    public DistantShadow DistantShadowComponent;

    [Token(Token = "0x4005E48")]
    [FieldOffset(Offset = "0xB0")]
    public RenderTexture MomentsRT;

    [Token(Token = "0x4005E49")]
    [FieldOffset(Offset = "0xB8")]
    public RenderTexture MomentsRTBackground;

    [Token(Token = "0x4005E4A")]
    [FieldOffset(Offset = "0xC0")]
    public RenderTexture MomentsRT1;

    [Token(Token = "0x4005E4B")]
    [FieldOffset(Offset = "0xC8")]
    public RenderTexture MomentsRT1Background;

    [Token(Token = "0x4005E4C")]
    [FieldOffset(Offset = "0xD0")]
    public RenderTexture FogAlphaRT;

    [Token(Token = "0x4005E4D")]
    [FieldOffset(Offset = "0xD8")]
    public RenderTexture FogAlphaRTBackground;

    [Token(Token = "0x4005E4E")]
    [FieldOffset(Offset = "0xE0")]
    public RenderTexture MomentsRT_Quarter;

    [Token(Token = "0x4005E4F")]
    [FieldOffset(Offset = "0xE8")]
    public RenderTexture MomentsRT1_Quarter;

    [Token(Token = "0x4005E50")]
    [FieldOffset(Offset = "0xF0")]
    public RenderTexture TransparentOutput_Quarter;

    [Token(Token = "0x4005E51")]
    [FieldOffset(Offset = "0xF8")]
    public RenderTexture TransparentOutput_QuarterBlurBuf;

    [Token(Token = "0x4005E52")]
    [FieldOffset(Offset = "0x100")]
    public RenderTexture TransparentOutput_HiRes;

    [Token(Token = "0x4005E53")]
    [FieldOffset(Offset = "0x108")]
    public RenderTexture TransparentOutput_HiResBlurBuf;

    [Token(Token = "0x4005E54")]
    [FieldOffset(Offset = "0x110")]
    public RenderTexture TransmittanceSumRcp;

    [Token(Token = "0x4005E55")]
    [FieldOffset(Offset = "0x118")]
    public RenderTexture TransmittanceSumRcpBackground;

    [Token(Token = "0x4005E56")]
    [FieldOffset(Offset = "0x120")]
    public RenderTexture TransmittanceSumRcpQuarter;

    [Token(Token = "0x4005E57")]
    [FieldOffset(Offset = "0x128")]
    public RenderTexture StubDepth;

    [Token(Token = "0x4005E58")]
    [FieldOffset(Offset = "0x130")]
    public RenderTexture StubDepth_Quarter;

    [Token(Token = "0x4005E59")]
    [FieldOffset(Offset = "0x138")]
    public RenderTexture OpaqueRT;

    [Token(Token = "0x4005E5A")]
    [FieldOffset(Offset = "0x140")]
    public RenderTexture TransparentsRT;

    [Token(Token = "0x4005E5B")]
    [FieldOffset(Offset = "0x148")]
    public RenderTexture ForegroundRT;

    [Token(Token = "0x4005E5C")]
    [FieldOffset(Offset = "0x150")]
    public RenderTexture ScatterBlurBuffer0;

    [Token(Token = "0x4005E5D")]
    [FieldOffset(Offset = "0x158")]
    public RenderTexture ScatterBlurBuffer1;

    [Token(Token = "0x4005E5E")]
    [FieldOffset(Offset = "0x160")]
    public Material WindowsMaterial;

    [Token(Token = "0x4005E5F")]
    [FieldOffset(Offset = "0x168")]
    public int RenderTexturesWidth;

    [Token(Token = "0x4005E60")]
    [FieldOffset(Offset = "0x16C")]
    public int RenderTexturesHeight;

    [Token(Token = "0x4005E61")]
    [FieldOffset(Offset = "0x170")]
    public Vector3[] PNFactorsBuffer;

    [Token(Token = "0x4005E62")]
    [FieldOffset(Offset = "0x178")]
    public RenderTargetIdentifier[] _oitRTIs0;

    [Token(Token = "0x4005E63")]
    [FieldOffset(Offset = "0x180")]
    public RenderTargetIdentifier[] _oitRTIsBackground;

    [Token(Token = "0x4005E64")]
    [FieldOffset(Offset = "0x188")]
    public RenderTargetIdentifier[] _oitQuarterRTIs;

    [Token(Token = "0x4005E65")]
    [FieldOffset(Offset = "0x190")]
    public RenderTargetIdentifier _oitSumRcp;

    [Token(Token = "0x4005E66")]
    [FieldOffset(Offset = "0x1B8")]
    public RenderTargetIdentifier _oitSumRcpBackground;

    [Token(Token = "0x4005E67")]
    [FieldOffset(Offset = "0x1E0")]
    public RenderTargetIdentifier _oitSumRcpQuarter;

    [Token(Token = "0x4005E68")]
    [FieldOffset(Offset = "0x208")]
    public RenderTargetIdentifier _stubDepthRTI;

    [Token(Token = "0x4005E69")]
    [FieldOffset(Offset = "0x230")]
    public RenderTargetIdentifier _stubDepthQuarterRTI;

    [Token(Token = "0x4005E6A")]
    [FieldOffset(Offset = "0x258")]
    public RenderTargetIdentifier _opaqueRTI;

    [Token(Token = "0x4005E6B")]
    [FieldOffset(Offset = "0x280")]
    public RenderTargetIdentifier _transparentsRTI;

    [Token(Token = "0x4005E6C")]
    [FieldOffset(Offset = "0x2A8")]
    public RenderTargetIdentifier _foregroundMBOITResult;

    [Token(Token = "0x4005E6D")]
    [FieldOffset(Offset = "0x2D0")]
    public RenderTargetIdentifier _transparentOutputQuarterRTI;

    [Token(Token = "0x4005E6E")]
    [FieldOffset(Offset = "0x2F8")]
    public RenderTargetIdentifier _transparentOutputQuarterBlurBufRTI;

    [Token(Token = "0x4005E6F")]
    [FieldOffset(Offset = "0x320")]
    public RenderTargetIdentifier _finalOutputTarget;

    [Token(Token = "0x4005E70")]
    [FieldOffset(Offset = "0x348")]
    public GraphicsFence _unpackedIndexesWriteFence;

    [Token(Token = "0x4005E71")]
    [FieldOffset(Offset = "0x358")]
    public RenderTargetIdentifier[] _rtisToClear;

    [Token(Token = "0x4005E72")]
    [FieldOffset(Offset = "0x360")]
    public RenderTargetIdentifier[] _rtisToClearBackground;

    [Token(Token = "0x4005E73")]
    [FieldOffset(Offset = "0x368")]
    public RenderTargetIdentifier[] _rtisQuarterToClear;

    [Token(Token = "0x4005E74")]
    [FieldOffset(Offset = "0x370")]
    public RenderTexture _intermediateRT;

    [Token(Token = "0x4005E75")]
    [FieldOffset(Offset = "0x378")]
    public RenderTexture _intermediateRTOut;

    [Token(Token = "0x4005E76")]
    [FieldOffset(Offset = "0x380")]
    public RenderTargetIdentifier _intermediateRTI;

    [Token(Token = "0x4005E77")]
    [FieldOffset(Offset = "0x3A8")]
    public SSAA _ssaa;

    [Token(Token = "0x4005E78")]
    [FieldOffset(Offset = "0x3B0")]
    public bool _mboitScattering;

    [Token(Token = "0x4005E79")]
    [FieldOffset(Offset = "0x3B1")]
    public bool _isScatterThermalVisionIsEnabled;

    [Token(Token = "0x4005E7A")]
    [FieldOffset(Offset = "0x3B2")]
    public bool _todScatteringEnabled;

    [Token(Token = "0x4005E7B")]
    [FieldOffset(Offset = "0x3B8")]
    public RenderTexture _distantShadowLowResDepth;

    [Token(Token = "0x4005E7C")]
    [FieldOffset(Offset = "0x3C0")]
    public Renderer[] _particlesRenderers;

    [Token(Token = "0x6006692")]
    [Address(RVA = "0x20C6D50", Offset = "0x20C5750", VA = "0x1820C6D50")]
    public void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006692 token=0x6006692 RVA=0x20C6D50");
    }

    [Token(Token = "0x6006693")]
    [Address(RVA = "0xBEDD90", Offset = "0xBEC790", VA = "0x180BEDD90")]
    private void ReleaseSingleComputeBuffer(ref ComputeBuffer buf)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006693 token=0x6006693 RVA=0xBEDD90");
    }

    [Token(Token = "0x6006694")]
    [Address(RVA = "0x20C7030", Offset = "0x20C5A30", VA = "0x1820C7030")]
    private void ReleaseComputeBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006694 token=0x6006694 RVA=0x20C7030");
    }

    [Token(Token = "0x6006695")]
    [Address(RVA = "0x20C7110", Offset = "0x20C5B10", VA = "0x1820C7110")]
    private void DestroyRenderTexture(ref RenderTexture rt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006695 token=0x6006695 RVA=0x20C7110");
    }

    [Token(Token = "0x6006696")]
    [Address(RVA = "0x20C7360", Offset = "0x20C5D60", VA = "0x1820C7360")]
    public void ReleaseRenderTextures()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006696 token=0x6006696 RVA=0x20C7360");
    }

    [Token(Token = "0x6006697")]
    [Address(RVA = "0x20C74D0", Offset = "0x20C5ED0", VA = "0x1820C74D0")]
    public int GetCameraWidth(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006697 token=0x6006697 RVA=0x20C74D0");
    }

    [Token(Token = "0x6006698")]
    [Address(RVA = "0x20C7620", Offset = "0x20C6020", VA = "0x1820C7620")]
    public int GetCameraHeight(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006698 token=0x6006698 RVA=0x20C7620");
    }

    [Token(Token = "0x6006699")]
    [Address(RVA = "0x20C7770", Offset = "0x20C6170", VA = "0x1820C7770")]
    public bool ResolutionMismatched(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006699 token=0x6006699 RVA=0x20C7770");
    }

    [Token(Token = "0x600669A")]
    [Address(RVA = "0x20C77C0", Offset = "0x20C61C0", VA = "0x1820C77C0")]
    public bool MBOITScatter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600669A token=0x600669A RVA=0x20C77C0");
    }

    [Token(Token = "0x600669B")]
    [Address(RVA = "0x20C78D0", Offset = "0x20C62D0", VA = "0x1820C78D0")]
    public bool IsMBOITScatterToggled()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600669B token=0x600669B RVA=0x20C78D0");
    }

    [Token(Token = "0x600669C")]
    [Address(RVA = "0x20C7A00", Offset = "0x20C6400", VA = "0x1820C7A00")]
    public CameraRenderData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600669C token=0x600669C RVA=0x20C7A00");
    }
}
