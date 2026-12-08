// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace RenderStackStructure.FSR2;

[Token(Token = "0x2000386")]
public class FSR2Wrapper
{
    [Token(Token = "0x40017A2")]
    [FieldOffset(Offset = "0x10")]
    private ComputeShader _autogenReactiveShader;

    [Token(Token = "0x40017A3")]
    [FieldOffset(Offset = "0x18")]
    private ComputeShader _tcrAutogenShader;

    [Token(Token = "0x40017A4")]
    [FieldOffset(Offset = "0x20")]
    private ComputeShader _computeLuminancePyramidShader;

    [Token(Token = "0x40017A5")]
    [FieldOffset(Offset = "0x28")]
    private ComputeShader _reconstructPreviousDepthShader;

    [Token(Token = "0x40017A6")]
    [FieldOffset(Offset = "0x30")]
    private ComputeShader _depthClipShader;

    [Token(Token = "0x40017A7")]
    [FieldOffset(Offset = "0x38")]
    private ComputeShader _lockShader;

    [Token(Token = "0x40017A8")]
    [FieldOffset(Offset = "0x40")]
    private ComputeShader _accumulateShader;

    [Token(Token = "0x40017A9")]
    [FieldOffset(Offset = "0x48")]
    private ComputeShader _rcasShader;

    [Token(Token = "0x40017AA")]
    [FieldOffset(Offset = "0x50")]
    private CommandBuffer _cmdBuf;

    [Token(Token = "0x40017AB")]
    [FieldOffset(Offset = "0x58")]
    private CommandBuffer _cmdBufBeforeAlpha;

    [Token(Token = "0x40017AC")]
    [FieldOffset(Offset = "0x60")]
    private CommandBuffer _cmdBufAfterAlpha;

    [Token(Token = "0x40017AD")]
    [FieldOffset(Offset = "0x68")]
    private RenderTexture _upscaledBuf;

    [Token(Token = "0x40017AE")]
    [FieldOffset(Offset = "0x70")]
    private RenderTexture _beforeAlpha;

    [Token(Token = "0x40017AF")]
    [FieldOffset(Offset = "0x78")]
    private RenderTexture _beforeAlphaPrev0;

    [Token(Token = "0x40017B0")]
    [FieldOffset(Offset = "0x80")]
    private RenderTexture _beforeAlphaPrev1;

    [Token(Token = "0x40017B1")]
    [FieldOffset(Offset = "0x88")]
    private RenderTexture _afterAlpha;

    [Token(Token = "0x40017B2")]
    [FieldOffset(Offset = "0x90")]
    private RenderTexture _afterAlphaPrev0;

    [Token(Token = "0x40017B3")]
    [FieldOffset(Offset = "0x98")]
    private RenderTexture _afterAlphaPrev1;

    [Token(Token = "0x40017B4")]
    [FieldOffset(Offset = "0xA0")]
    private RenderTexture _spd_global_atomic;

    [Token(Token = "0x40017B5")]
    [FieldOffset(Offset = "0xA8")]
    private RenderTexture _img_mip;

    [Token(Token = "0x40017B6")]
    [FieldOffset(Offset = "0xB0")]
    private RenderTexture _exposure;

    [Token(Token = "0x40017B7")]
    [FieldOffset(Offset = "0xB8")]
    private RenderTexture _reactive_mask;

    [Token(Token = "0x40017B8")]
    [FieldOffset(Offset = "0xC0")]
    private RenderTexture _transparency_and_composition_mask;

    [Token(Token = "0x40017B9")]
    [FieldOffset(Offset = "0xC8")]
    private RenderTexture _dilated_motion_vectors0;

    [Token(Token = "0x40017BA")]
    [FieldOffset(Offset = "0xD0")]
    private RenderTexture _dilated_motion_vectors1;

    [Token(Token = "0x40017BB")]
    [FieldOffset(Offset = "0xD8")]
    private RenderTexture _internal_upscaled_color0;

    [Token(Token = "0x40017BC")]
    [FieldOffset(Offset = "0xE0")]
    private RenderTexture _internal_upscaled_color1;

    [Token(Token = "0x40017BD")]
    [FieldOffset(Offset = "0xE8")]
    private RenderTexture _lock_status0;

    [Token(Token = "0x40017BE")]
    [FieldOffset(Offset = "0xF0")]
    private RenderTexture _lock_status1;

    [Token(Token = "0x40017BF")]
    [FieldOffset(Offset = "0xF8")]
    private RenderTexture _prepared_input_color;

    [Token(Token = "0x40017C0")]
    [FieldOffset(Offset = "0x100")]
    private RenderTexture _luma_history0;

    [Token(Token = "0x40017C1")]
    [FieldOffset(Offset = "0x108")]
    private RenderTexture _luma_history1;

    [Token(Token = "0x40017C2")]
    [FieldOffset(Offset = "0x110")]
    private RenderTexture _lock_input_luma;

    [Token(Token = "0x40017C3")]
    [FieldOffset(Offset = "0x118")]
    private RenderTexture _new_locks;

    [Token(Token = "0x40017C4")]
    [FieldOffset(Offset = "0x120")]
    private RenderTexture _dilatedDepth;

    [Token(Token = "0x40017C5")]
    [FieldOffset(Offset = "0x128")]
    private RenderTexture _dilated_reactive_masks;

    [Token(Token = "0x40017C6")]
    [FieldOffset(Offset = "0x130")]
    private RenderTexture _reconstructed_previous_nearest_depth;

    [Token(Token = "0x40017C7")]
    [FieldOffset(Offset = "0x138")]
    private Camera _mainCamera;

    [Token(Token = "0x40017C8")]
    [FieldOffset(Offset = "0x140")]
    private MaterialPropertyBlock _propertiesOut;

    [Token(Token = "0x40017C9")]
    [FieldOffset(Offset = "0x148")]
    private int mipCount;

    [Token(Token = "0x40017CA")]
    [FieldOffset(Offset = "0x14C")]
    private bool isOddFrame;

    [Token(Token = "0x40017CB")]
    [FieldOffset(Offset = "0x150")]
    private int frameNum;

    [Token(Token = "0x40017CC")]
    [FieldOffset(Offset = "0x154")]
    private float jitterPhaseCount;

    [Token(Token = "0x40017CD")]
    [FieldOffset(Offset = "0x158")]
    private Material _matCopySources;

    [Token(Token = "0x40017CE")]
    [FieldOffset(Offset = "0x160")]
    private Mesh _mesh;

    [Token(Token = "0x40017CF")]
    [FieldOffset(Offset = "0x168")]
    private int[] rcasConfig;

    [Token(Token = "0x40017D0")]
    [FieldOffset(Offset = "0x170")]
    private int[] zeroIntVec;

    [Token(Token = "0x40017D1")]
    [FieldOffset(Offset = "0x178")]
    private float[] zeroFloatVec;

    [Token(Token = "0x40017D2")]
    [FieldOffset(Offset = "0x180")]
    private int[] renderSize;

    [Token(Token = "0x40017D3")]
    [FieldOffset(Offset = "0x188")]
    private int[] displaySize;

    [Token(Token = "0x40017D4")]
    [FieldOffset(Offset = "0x190")]
    private float[] jitterVec;

    [Token(Token = "0x40017D5")]
    [FieldOffset(Offset = "0x198")]
    private float[] deviceToViewDepthVec;

    [Token(Token = "0x40017D6")]
    [FieldOffset(Offset = "0x1A0")]
    private float[] tempFloatVec;

    [Token(Token = "0x40017D7")]
    [FieldOffset(Offset = "0x1A8")]
    private int[] tempIntVec;

    [Token(Token = "0x40017D8")]
    [FieldOffset(Offset = "0x1B0")]
    private bool _bAfterAlphaSourceIsChanged;

    [Token(Token = "0x40017D9")]
    [FieldOffset(Offset = "0x1B8")]
    private RenderTargetIdentifier _rtAfterAlphaSource;

    [Token(Token = "0x60017C4")]
    [Address(RVA = "0x4A68550", Offset = "0x4A66F50", VA = "0x184A68550")]
    public FSR2Wrapper(Fsr2Settings settings, CommandBuffer beforeAlphaBuffer, CommandBuffer afterAlphaBuffer, Mesh quad)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C4 token=0x60017C4 RVA=0x4A68550");
    }

    [Token(Token = "0x60017C5")]
    [Address(RVA = "0x4A68660", Offset = "0x4A67060", VA = "0x184A68660")]
    public FSR2Wrapper(
        CommandBuffer beforeAlphaBuffer,
        CommandBuffer afterAlphaBuffer,
        ComputeShader autogenReactiveShader,
        ComputeShader tcrAutogenShader,
        ComputeShader computeLuminancePyramidShader,
        ComputeShader reconstructPreviousDepthShader,
        ComputeShader depthClipShader,
        ComputeShader lockShader,
        ComputeShader accumulateShader,
        ComputeShader RCASShader,
        Material CopyDLSSSourcesMat
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C5 token=0x60017C5 RVA=0x4A68660");
    }

    [Token(Token = "0x60017C6")]
    [Address(RVA = "0x4A69000", Offset = "0x4A67A00", VA = "0x184A69000")]
    private void Set_cbFSR2_Constants(ComputeShader shader, CommandBuffer cmdBuf)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C6 token=0x60017C6 RVA=0x4A69000");
    }

    [Token(Token = "0x60017C7")]
    [Address(RVA = "0x4A69740", Offset = "0x4A68140", VA = "0x184A69740")]
    private void CreateTextureInternal(ref RenderTexture renderTexture, int width, int height, GraphicsFormat format, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C7 token=0x60017C7 RVA=0x4A69740");
    }

    [Token(Token = "0x60017C8")]
    [Address(RVA = "0x4A698E0", Offset = "0x4A682E0", VA = "0x184A698E0")]
    private void CreateTextureInternal(ref RenderTexture renderTexture, int width, int height, RenderTextureFormat format, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C8 token=0x60017C8 RVA=0x4A698E0");
    }

    [Token(Token = "0x60017C9")]
    [Address(RVA = "0x4A69A80", Offset = "0x4A68480", VA = "0x184A69A80")]
    private void CalcDeviceDepthToViewSpaceDepthParams(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017C9 token=0x60017C9 RVA=0x4A69A80");
    }

    [Token(Token = "0x60017CA")]
    [Address(RVA = "0x4A6A080", Offset = "0x4A68A80", VA = "0x184A6A080")]
    public void SetAfterTransparentRT(RenderTexture rt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017CA token=0x60017CA RVA=0x4A6A080");
    }

    [Token(Token = "0x60017CB")]
    [Address(RVA = "0x4A6A280", Offset = "0x4A68C80", VA = "0x184A6A280")]
    public void PrepareOutput(
        RenderTexture source,
        RenderTexture destination,
        Vector2 jitter,
        int sampleCount,
        Camera mainCamera,
        bool opticOrCollimator,
        CommandBuffer externalCommandBuffer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017CB token=0x60017CB RVA=0x4A6A280");
    }

    [Token(Token = "0x60017CC")]
    [Address(RVA = "0x4A6DD90", Offset = "0x4A6C790", VA = "0x184A6DD90")]
    private void ReleaseRenderTexture(ref RenderTexture renderTexture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017CC token=0x60017CC RVA=0x4A6DD90");
    }

    [Token(Token = "0x60017CD")]
    [Address(RVA = "0x4A6DF40", Offset = "0x4A6C940", VA = "0x184A6DF40")]
    public void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060017CD token=0x60017CD RVA=0x4A6DF40");
    }
}
