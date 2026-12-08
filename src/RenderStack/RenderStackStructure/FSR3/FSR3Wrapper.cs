// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace RenderStackStructure.FSR3;

[Token(Token = "0x2000382")]
public class FSR3Wrapper
{
    [Token(Token = "0x4001750")]
    [FieldOffset(Offset = "0x10")]
    private ComputeShader _autogenReactiveShader;

    [Token(Token = "0x4001751")]
    [FieldOffset(Offset = "0x18")]
    private ComputeShader _tcrAutogenShader;

    [Token(Token = "0x4001752")]
    [FieldOffset(Offset = "0x20")]
    private ComputeShader _computeLuminancePyramidShader;

    [Token(Token = "0x4001753")]
    [FieldOffset(Offset = "0x28")]
    private ComputeShader _reconstructPreviousDepthShader;

    [Token(Token = "0x4001754")]
    [FieldOffset(Offset = "0x30")]
    private ComputeShader _depthClipShader;

    [Token(Token = "0x4001755")]
    [FieldOffset(Offset = "0x38")]
    private ComputeShader _lockShader;

    [Token(Token = "0x4001756")]
    [FieldOffset(Offset = "0x40")]
    private ComputeShader _accumulateShader;

    [Token(Token = "0x4001757")]
    [FieldOffset(Offset = "0x48")]
    private ComputeShader _rcasShader;

    [Token(Token = "0x4001758")]
    [FieldOffset(Offset = "0x50")]
    private CommandBuffer _cmdBuf;

    [Token(Token = "0x4001759")]
    [FieldOffset(Offset = "0x58")]
    private CommandBuffer _cmdBufBeforeAlpha;

    [Token(Token = "0x400175A")]
    [FieldOffset(Offset = "0x60")]
    private CommandBuffer _cmdBufAfterAlpha;

    [Token(Token = "0x400175B")]
    [FieldOffset(Offset = "0x68")]
    private RenderTexture _upscaledBuf;

    [Token(Token = "0x400175C")]
    [FieldOffset(Offset = "0x70")]
    private RenderTexture _beforeAlpha;

    [Token(Token = "0x400175D")]
    [FieldOffset(Offset = "0x78")]
    private RenderTexture _beforeAlphaPrev0;

    [Token(Token = "0x400175E")]
    [FieldOffset(Offset = "0x80")]
    private RenderTexture _beforeAlphaPrev1;

    [Token(Token = "0x400175F")]
    [FieldOffset(Offset = "0x88")]
    private RenderTexture _afterAlpha;

    [Token(Token = "0x4001760")]
    [FieldOffset(Offset = "0x90")]
    private RenderTexture _afterAlphaPrev0;

    [Token(Token = "0x4001761")]
    [FieldOffset(Offset = "0x98")]
    private RenderTexture _afterAlphaPrev1;

    [Token(Token = "0x4001762")]
    [FieldOffset(Offset = "0xA0")]
    private RenderTexture _spd_global_atomic;

    [Token(Token = "0x4001763")]
    [FieldOffset(Offset = "0xA8")]
    private RenderTexture _img_mip;

    [Token(Token = "0x4001764")]
    [FieldOffset(Offset = "0xB0")]
    private RenderTexture _exposure;

    [Token(Token = "0x4001765")]
    [FieldOffset(Offset = "0xB8")]
    private RenderTexture _reactive_mask;

    [Token(Token = "0x4001766")]
    [FieldOffset(Offset = "0xC0")]
    private RenderTexture _transparency_and_composition_mask;

    [Token(Token = "0x4001767")]
    [FieldOffset(Offset = "0xC8")]
    private RenderTexture _dilated_motion_vectors0;

    [Token(Token = "0x4001768")]
    [FieldOffset(Offset = "0xD0")]
    private RenderTexture _dilated_motion_vectors1;

    [Token(Token = "0x4001769")]
    [FieldOffset(Offset = "0xD8")]
    private RenderTexture _internal_upscaled_color0;

    [Token(Token = "0x400176A")]
    [FieldOffset(Offset = "0xE0")]
    private RenderTexture _internal_upscaled_color1;

    [Token(Token = "0x400176B")]
    [FieldOffset(Offset = "0xE8")]
    private RenderTexture _lock_status0;

    [Token(Token = "0x400176C")]
    [FieldOffset(Offset = "0xF0")]
    private RenderTexture _lock_status1;

    [Token(Token = "0x400176D")]
    [FieldOffset(Offset = "0xF8")]
    private RenderTexture _prepared_input_color;

    [Token(Token = "0x400176E")]
    [FieldOffset(Offset = "0x100")]
    private RenderTexture _luma_history0;

    [Token(Token = "0x400176F")]
    [FieldOffset(Offset = "0x108")]
    private RenderTexture _luma_history1;

    [Token(Token = "0x4001770")]
    [FieldOffset(Offset = "0x110")]
    private RenderTexture _lock_input_luma;

    [Token(Token = "0x4001771")]
    [FieldOffset(Offset = "0x118")]
    private RenderTexture _new_locks;

    [Token(Token = "0x4001772")]
    [FieldOffset(Offset = "0x120")]
    private RenderTexture _dilatedDepth;

    [Token(Token = "0x4001773")]
    [FieldOffset(Offset = "0x128")]
    private RenderTexture _dilated_reactive_masks;

    [Token(Token = "0x4001774")]
    [FieldOffset(Offset = "0x130")]
    private RenderTexture _reconstructed_previous_nearest_depth;

    [Token(Token = "0x4001775")]
    [FieldOffset(Offset = "0x138")]
    private Camera _mainCamera;

    [Token(Token = "0x4001776")]
    [FieldOffset(Offset = "0x140")]
    private MaterialPropertyBlock _propertiesOut;

    [Token(Token = "0x4001777")]
    [FieldOffset(Offset = "0x148")]
    private int mipCount;

    [Token(Token = "0x4001778")]
    [FieldOffset(Offset = "0x14C")]
    private bool isOddFrame;

    [Token(Token = "0x4001779")]
    [FieldOffset(Offset = "0x150")]
    private int frameNum;

    [Token(Token = "0x400177A")]
    [FieldOffset(Offset = "0x154")]
    private float jitterPhaseCount;

    [Token(Token = "0x400177B")]
    [FieldOffset(Offset = "0x158")]
    private Material _matCopySources;

    [Token(Token = "0x400177C")]
    [FieldOffset(Offset = "0x160")]
    private Mesh _mesh;

    [Token(Token = "0x400177D")]
    [FieldOffset(Offset = "0x168")]
    private int[] rcasConfig;

    [Token(Token = "0x400177E")]
    [FieldOffset(Offset = "0x170")]
    private int[] zeroIntVec;

    [Token(Token = "0x400177F")]
    [FieldOffset(Offset = "0x178")]
    private float[] zeroFloatVec;

    [Token(Token = "0x4001780")]
    [FieldOffset(Offset = "0x180")]
    private int[] renderSize;

    [Token(Token = "0x4001781")]
    [FieldOffset(Offset = "0x188")]
    private int[] displaySize;

    [Token(Token = "0x4001782")]
    [FieldOffset(Offset = "0x190")]
    private float[] jitterVec;

    [Token(Token = "0x4001783")]
    [FieldOffset(Offset = "0x198")]
    private float[] deviceToViewDepthVec;

    [Token(Token = "0x4001784")]
    [FieldOffset(Offset = "0x1A0")]
    private float[] tempFloatVec;

    [Token(Token = "0x4001785")]
    [FieldOffset(Offset = "0x1A8")]
    private int[] tempIntVec;

    [Token(Token = "0x4001786")]
    [FieldOffset(Offset = "0x1B0")]
    private bool _bAfterAlphaSourceIsChanged;

    [Token(Token = "0x4001787")]
    [FieldOffset(Offset = "0x1B8")]
    private RenderTargetIdentifier _rtAfterAlphaSource;

    [Token(Token = "0x6001792")]
    [Address(RVA = "0x4A61630", Offset = "0x4A60030", VA = "0x184A61630")]
    public FSR3Wrapper(Fsr3Settings settings, CommandBuffer beforeAlphaBuffer, CommandBuffer afterAlphaBuffer, Mesh quad)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001792 token=0x6001792 RVA=0x4A61630");
    }

    [Token(Token = "0x6001793")]
    [Address(RVA = "0x4A61740", Offset = "0x4A60140", VA = "0x184A61740")]
    private FSR3Wrapper(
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001793 token=0x6001793 RVA=0x4A61740");
    }

    [Token(Token = "0x6001794")]
    [Address(RVA = "0x4A620E0", Offset = "0x4A60AE0", VA = "0x184A620E0")]
    private void Set_cbFSR3_Constants(ComputeShader shader, CommandBuffer cmdBuf)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001794 token=0x6001794 RVA=0x4A620E0");
    }

    [Token(Token = "0x6001795")]
    [Address(RVA = "0x4A62820", Offset = "0x4A61220", VA = "0x184A62820")]
    private void CreateTextureInternal(ref RenderTexture renderTexture, int width, int height, GraphicsFormat format, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001795 token=0x6001795 RVA=0x4A62820");
    }

    [Token(Token = "0x6001796")]
    [Address(RVA = "0x4A629C0", Offset = "0x4A613C0", VA = "0x184A629C0")]
    private void CreateTextureInternal(ref RenderTexture renderTexture, int width, int height, RenderTextureFormat format, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001796 token=0x6001796 RVA=0x4A629C0");
    }

    [Token(Token = "0x6001797")]
    [Address(RVA = "0x4A62B60", Offset = "0x4A61560", VA = "0x184A62B60")]
    private void CalcDeviceDepthToViewSpaceDepthParams(Camera camera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001797 token=0x6001797 RVA=0x4A62B60");
    }

    [Token(Token = "0x6001798")]
    [Address(RVA = "0x4A63160", Offset = "0x4A61B60", VA = "0x184A63160")]
    public void SetAfterTransparentRT(RenderTexture rt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001798 token=0x6001798 RVA=0x4A63160");
    }

    [Token(Token = "0x6001799")]
    [Address(RVA = "0x4A63360", Offset = "0x4A61D60", VA = "0x184A63360")]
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001799 token=0x6001799 RVA=0x4A63360");
    }

    [Token(Token = "0x600179A")]
    [Address(RVA = "0x4A66E70", Offset = "0x4A65870", VA = "0x184A66E70")]
    private void ReleaseRenderTexture(ref RenderTexture renderTexture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600179A token=0x600179A RVA=0x4A66E70");
    }

    [Token(Token = "0x600179B")]
    [Address(RVA = "0x4A67020", Offset = "0x4A65A20", VA = "0x184A67020")]
    public void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600179B token=0x600179B RVA=0x4A67020");
    }
}
