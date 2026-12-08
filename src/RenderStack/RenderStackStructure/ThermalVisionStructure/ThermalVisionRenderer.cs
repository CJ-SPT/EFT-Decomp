// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using RenderStackStructure.ThermalVisionStructure.Controllers;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ThermalVisionStructure;

[Token(Token = "0x2000130")]
public class ThermalVisionRenderer : IFeatureRenderer
{
    [Token(Token = "0x4000969")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ThermalVisionOnId;

    [Token(Token = "0x400096A")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int FinalRTId;

    [Token(Token = "0x400096B")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int NoiseRTId;

    [Token(Token = "0x400096C")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int RampTexId;

    [Token(Token = "0x400096D")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int MainTexColorCoefId;

    [Token(Token = "0x400096E")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int MinimumTemperatureValueId;

    [Token(Token = "0x400096F")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int NoiseId;

    [Token(Token = "0x4000970")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int NoiseIntensityId;

    [Token(Token = "0x4000971")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int DepthFadeId;

    [Token(Token = "0x4000972")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int RampShiftId;

    [Token(Token = "0x4000973")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int RadiusBlurId;

    [Token(Token = "0x4000974")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int BiasId;

    [Token(Token = "0x4000975")]
    private const string THERMAL_VISION_NAME = "Thermal Vision";

    [Token(Token = "0x4000976")]
    private const string COPY_G_BUFFER_NAME = "CopyGBuffer";

    [Token(Token = "0x4000977")]
    private const string THERMAL_NOISE_NAME = "Thermal Vision Noise";

    [Token(Token = "0x4000978")]
    private const int NOISE_PASS = 1;

    [Token(Token = "0x4000979")]
    private const string SCOPE_BEING_NAME = "Thermal Vision Scope Being";

    [Token(Token = "0x400097A")]
    private const string SCOPE_END_NAME = "Thermal Vision Scope End";

    [Token(Token = "0x400097B")]
    [FieldOffset(Offset = "0x10")]
    private readonly ThermalVision _feature;

    [Token(Token = "0x400097C")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _featureContext;

    [Token(Token = "0x400097D")]
    [FieldOffset(Offset = "0x20")]
    private readonly ThermalVisionProfile _profile;

    [Token(Token = "0x400097E")]
    [FieldOffset(Offset = "0x28")]
    private readonly StuckFPSController _stuckFpsController;

    [Token(Token = "0x400097F")]
    [FieldOffset(Offset = "0x30")]
    private readonly MotionBlurController _motionBlurController;

    [Token(Token = "0x4000980")]
    [FieldOffset(Offset = "0x38")]
    private readonly GlitchController _glitchController;

    [Token(Token = "0x4000981")]
    [FieldOffset(Offset = "0x40")]
    private readonly PixelationController _pixelationController;

    [Token(Token = "0x4000982")]
    [FieldOffset(Offset = "0x48")]
    private readonly CommandBuffer _shaderStateBeforeGBufferCb;

    [Token(Token = "0x4000983")]
    [FieldOffset(Offset = "0x50")]
    private readonly CommandBuffer _shaderStateCleanupCb;

    [Token(Token = "0x4000984")]
    [FieldOffset(Offset = "0x58")]
    private readonly CommandBuffer _thermalVisionCb;

    [Token(Token = "0x4000985")]
    [FieldOffset(Offset = "0x60")]
    private readonly CommandBuffer _copyGBufferCb;

    [Token(Token = "0x4000986")]
    [FieldOffset(Offset = "0x68")]
    private readonly CommandBuffer _noiseCb;

    [Token(Token = "0x4000987")]
    [FieldOffset(Offset = "0x70")]
    private readonly Material _material;

    [Token(Token = "0x4000988")]
    [FieldOffset(Offset = "0x78")]
    private readonly bool _isNoiseSupported;

    [Token(Token = "0x4000989")]
    [FieldOffset(Offset = "0x80")]
    private ThermalVisionState _activeState;

    [Token(Token = "0x400098A")]
    [FieldOffset(Offset = "0x88")]
    private ThermalVisionRuntimeSettings _runtimeSettings;

    [Token(Token = "0x400098B")]
    [FieldOffset(Offset = "0x90")]
    private bool _isActive;

    [Token(Token = "0x17000380")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x600084E")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600084E token=0x600084E RVA=0x6C36F0"); }
    }

    [Token(Token = "0x600084F")]
    [Address(RVA = "0x4ADDF20", Offset = "0x4ADC920", VA = "0x184ADDF20")]
    public ThermalVisionRenderer(ThermalVision feature, FeatureContext featureContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600084F token=0x600084F RVA=0x4ADDF20");
    }

    [Token(Token = "0x6000850")]
    [Address(RVA = "0x4ADEFB0", Offset = "0x4ADD9B0", VA = "0x184ADEFB0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000850 token=0x6000850 RVA=0x4ADEFB0");
    }

    [Token(Token = "0x6000851")]
    [Address(RVA = "0x4ADF600", Offset = "0x4ADE000", VA = "0x184ADF600")]
    private void AddShaderStateCommandBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000851 token=0x6000851 RVA=0x4ADF600");
    }

    [Token(Token = "0x6000852")]
    [Address(RVA = "0x4ADF7D0", Offset = "0x4ADE1D0", VA = "0x184ADF7D0")]
    private void RemoveShaderStateCommandBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000852 token=0x6000852 RVA=0x4ADF7D0");
    }

    [Token(Token = "0x6000853")]
    [Address(RVA = "0x4ADF9A0", Offset = "0x4ADE3A0", VA = "0x184ADF9A0")]
    private void RebuildShaderStateSetupCommandBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000853 token=0x6000853 RVA=0x4ADF9A0");
    }

    [Token(Token = "0x6000854")]
    [Address(RVA = "0x4ADFAF0", Offset = "0x4ADE4F0", VA = "0x184ADFAF0")]
    private void RebuildShaderStateCleanupCommandBuffer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000854 token=0x6000854 RVA=0x4ADFAF0");
    }

    [Token(Token = "0x6000855")]
    [Address(RVA = "0x4ADFC20", Offset = "0x4ADE620", VA = "0x184ADFC20")]
    private void OnStateApplied(RenderStackStructure.Data.CameraType cameraType, ThermalVisionState state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000855 token=0x6000855 RVA=0x4ADFC20");
    }

    [Token(Token = "0x6000856")]
    [Address(RVA = "0x4ADFE30", Offset = "0x4ADE830", VA = "0x184ADFE30")]
    private void OnActivated(RenderStackStructure.Data.CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000856 token=0x6000856 RVA=0x4ADFE30");
    }

    [Token(Token = "0x6000857")]
    [Address(RVA = "0x4AE0080", Offset = "0x4ADEA80", VA = "0x184AE0080")]
    private void OnDeactivated(RenderStackStructure.Data.CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000857 token=0x6000857 RVA=0x4AE0080");
    }

    [Token(Token = "0x6000858")]
    [Address(RVA = "0x4AE03A0", Offset = "0x4ADEDA0", VA = "0x184AE03A0", Slot = "6")]
    public void Render()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000858 token=0x6000858 RVA=0x4AE03A0");
    }

    [Token(Token = "0x6000859")]
    [Address(RVA = "0x4AE0B70", Offset = "0x4ADF570", VA = "0x184AE0B70")]
    private void RenderNoise()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000859 token=0x6000859 RVA=0x4AE0B70");
    }

    [Token(Token = "0x600085A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600085A token=0x600085A RVA=0x6C2000");
    }

    [Token(Token = "0x600085B")]
    [Address(RVA = "0x4AE0FD0", Offset = "0x4ADF9D0", VA = "0x184AE0FD0")]
    private void SetMaterialProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600085B token=0x600085B RVA=0x4AE0FD0");
    }

    [Token(Token = "0x600085C")]
    [Address(RVA = "0x4AE12B0", Offset = "0x4ADFCB0", VA = "0x184AE12B0")]
    static ThermalVisionRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600085C token=0x600085C RVA=0x4AE12B0");
    }
}
