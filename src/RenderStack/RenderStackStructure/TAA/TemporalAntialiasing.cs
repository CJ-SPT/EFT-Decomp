// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.TAA;

[Token(Token = "0x2000394")]
public class TemporalAntialiasing : IAntialiasing
{
    [Token(Token = "0x2000395")]
    private enum Pass
    {
        [Token(Token = "0x400184C")]
        SolverDilate,

        [Token(Token = "0x400184D")]
        SolverNoDilate,
    }

    [Token(Token = "0x4001837")]
    [FieldOffset(Offset = "0x10")]
    private readonly TemporalAntialiasingSettings _settings;

    [Token(Token = "0x4001838")]
    [FieldOffset(Offset = "0x18")]
    private readonly FeatureContext _context;

    [Token(Token = "0x4001839")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int JitterId;

    [Token(Token = "0x400183A")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int SharpnessId;

    [Token(Token = "0x400183B")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int MoveSpeedId;

    [Token(Token = "0x400183C")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int FinalBlendParametersId;

    [Token(Token = "0x400183D")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int HistoryTexId;

    [Token(Token = "0x400183E")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int JitterOffsetsId;

    [Token(Token = "0x400183F")]
    private const string HistoryNamePrefix = "Temporal Anti-aliasing History id #";

    [Token(Token = "0x4001840")]
    private const int HistoryTexturesCount = 2;

    [Token(Token = "0x4001841")]
    private const float MotionAmplification = 6000f;

    [Token(Token = "0x4001842")]
    [FieldOffset(Offset = "0x20")]
    private readonly JitterMath _jitterMath;

    [Token(Token = "0x4001843")]
    [FieldOffset(Offset = "0x28")]
    private RenderTexture[] _historyTextures;

    [Token(Token = "0x4001844")]
    [FieldOffset(Offset = "0x30")]
    private int _historyPingPong;

    [Token(Token = "0x4001845")]
    [FieldOffset(Offset = "0x38")]
    private readonly RenderTargetIdentifier[] _renderResults;

    [Token(Token = "0x4001846")]
    [FieldOffset(Offset = "0x40")]
    private bool _doResetHistory;

    [Token(Token = "0x4001847")]
    [FieldOffset(Offset = "0x48")]
    private readonly MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x4001848")]
    [FieldOffset(Offset = "0x50")]
    private readonly CommandBuffer _commandBuffer;

    [Token(Token = "0x4001849")]
    [FieldOffset(Offset = "0x58")]
    private readonly Material _material;

    [Token(Token = "0x400184A")]
    [FieldOffset(Offset = "0x60")]
    private readonly Material _copyMaterial;

    [Token(Token = "0x170008EA")]
    public DepthTextureMode DepthTextureMode
    {
        [Token(Token = "0x600182C")]
        [Address(RVA = "0xB5BC10", Offset = "0xB5A610", VA = "0x180B5BC10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600182C token=0x600182C RVA=0xB5BC10"); }
    }

    [Token(Token = "0x600182D")]
    [Address(RVA = "0x4A728A0", Offset = "0x4A712A0", VA = "0x184A728A0")]
    public bool IsSupported()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600182D token=0x600182D RVA=0x4A728A0");
    }

    [Token(Token = "0x600182E")]
    [Address(RVA = "0x4A72930", Offset = "0x4A71330", VA = "0x184A72930")]
    public TemporalAntialiasing(TemporalAntialiasingSettings settings, FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600182E token=0x600182E RVA=0x4A72930");
    }

    [Token(Token = "0x600182F")]
    [Address(RVA = "0x4A72DD0", Offset = "0x4A717D0", VA = "0x184A72DD0", Slot = "5")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600182F token=0x600182F RVA=0x4A72DD0");
    }

    [Token(Token = "0x6001830")]
    [Address(RVA = "0x4A72FC0", Offset = "0x4A719C0", VA = "0x184A72FC0", Slot = "6")]
    public void PrepareRender(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001830 token=0x6001830 RVA=0x4A72FC0");
    }

    [Token(Token = "0x6001831")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public void NotifySizeChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001831 token=0x6001831 RVA=0x6C2000");
    }

    [Token(Token = "0x6001832")]
    [Address(RVA = "0x4A735C0", Offset = "0x4A71FC0", VA = "0x184A735C0", Slot = "7")]
    public void Render(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001832 token=0x6001832 RVA=0x4A735C0");
    }

    [Token(Token = "0x6001833")]
    [Address(RVA = "0x4A74190", Offset = "0x4A72B90", VA = "0x184A74190")]
    private void GrabHistoryTextures(out RenderTexture historyRead, out RenderTexture historyWrite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001833 token=0x6001833 RVA=0x4A74190");
    }

    [Token(Token = "0x6001834")]
    [Address(RVA = "0x4A742B0", Offset = "0x4A72CB0", VA = "0x184A742B0")]
    private RenderTexture CheckHistory(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001834 token=0x6001834 RVA=0x4A742B0");
    }

    [Token(Token = "0x6001835")]
    [Address(RVA = "0x4A748A0", Offset = "0x4A732A0", VA = "0x184A748A0")]
    private void BlitFullscreenTriangle(RenderTargetIdentifier source, RenderTargetIdentifier destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001835 token=0x6001835 RVA=0x4A748A0");
    }

    [Token(Token = "0x6001836")]
    [Address(RVA = "0x4A74AB0", Offset = "0x4A734B0", VA = "0x184A74AB0")]
    static TemporalAntialiasing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001836 token=0x6001836 RVA=0x4A74AB0");
    }
}
