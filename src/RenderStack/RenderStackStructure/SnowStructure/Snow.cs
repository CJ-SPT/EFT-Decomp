// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using RenderStackStructure.PrecipitationOcclusionStructure;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.SnowStructure;

[Token(Token = "0x2000162")]
public sealed class Snow : IFeature
{
    [Token(Token = "0x4000AE3")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int AmountId;

    [Token(Token = "0x4000AE4")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int TilingFactorId;

    [Token(Token = "0x4000AE5")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int NoiseTilingFactorId;

    [Token(Token = "0x4000AE6")]
    [FieldOffset(Offset = "0x10")]
    private readonly SnowProfile _profile;

    [Token(Token = "0x4000AE7")]
    [FieldOffset(Offset = "0x18")]
    private readonly Dictionary<RenderStackStructure.Data.CameraType, SnowRenderer> _renderers;

    [Token(Token = "0x4000AE8")]
    [FieldOffset(Offset = "0x20")]
    private PrecipitationOcclusion _occlusion;

    [Token(Token = "0x4000AE9")]
    [FieldOffset(Offset = "0x28")]
    private SnowMapData _map;

    [Token(Token = "0x4000AEA")]
    [FieldOffset(Offset = "0x6C")]
    [CompilerGenerated]
    private readonly float Amount__BackingField;

    [Token(Token = "0x17000402")]
    public float Amount
    {
        [Token(Token = "0x6000999")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000999 nativeRVA=0xBE6AC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Amount__BackingField;
        }
    }

    [Token(Token = "0x600099A")]
    [Address(RVA = "0x4AF3250", Offset = "0x4AF1C50", VA = "0x184AF3250")]
    public Snow(SnowProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600099A token=0x600099A RVA=0x4AF3250");
    }

    [Token(Token = "0x600099B")]
    [Address(RVA = "0x4AF33D0", Offset = "0x4AF1DD0", VA = "0x184AF33D0", Slot = "5")]
    public void Initialize(IFeatureSet featureSet, ICameraRegistry cameraRegistry)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600099B token=0x600099B RVA=0x4AF33D0");
    }

    [Token(Token = "0x600099C")]
    [Address(RVA = "0x4AF3680", Offset = "0x4AF2080", VA = "0x184AF3680", Slot = "4")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600099C token=0x600099C RVA=0x4AF3680");
    }

    [Token(Token = "0x600099D")]
    [Address(RVA = "0x4AF3840", Offset = "0x4AF2240", VA = "0x184AF3840")]
    public RenderTargetIdentifier GetExclusionTarget(RenderStackStructure.Data.CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600099D token=0x600099D RVA=0x4AF3840");
    }

    [Token(Token = "0x600099E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "6")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600099E token=0x600099E RVA=0x6C2000");
    }

    [Token(Token = "0x600099F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600099F token=0x600099F RVA=0x6C2000");
    }

    [Token(Token = "0x60009A0")]
    [Address(RVA = "0x4AF3940", Offset = "0x4AF2340", VA = "0x184AF3940", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009A0 token=0x60009A0 RVA=0x4AF3940");
    }

    [Token(Token = "0x60009A1")]
    [Address(RVA = "0x4AF3AE0", Offset = "0x4AF24E0", VA = "0x184AF3AE0")]
    private void UpdateMap(Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009A1 token=0x60009A1 RVA=0x4AF3AE0");
    }

    [Token(Token = "0x60009A2")]
    [Address(RVA = "0x4AF3DB0", Offset = "0x4AF27B0", VA = "0x184AF3DB0")]
    private SnowMapData CreateMap(Bounds bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009A2 token=0x60009A2 RVA=0x4AF3DB0");
    }

    [Token(Token = "0x60009A3")]
    [Address(RVA = "0x4AF4100", Offset = "0x4AF2B00", VA = "0x184AF4100")]
    static Snow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009A3 token=0x60009A3 RVA=0x4AF4100");
    }

    [Token(Token = "0x60009A4")]
    [Address(RVA = "0x4AF41C0", Offset = "0x4AF2BC0", VA = "0x184AF41C0")]
    [CompilerGenerated]
    private void _003CCreateRenderer_003Eb__12_0(RenderStackStructure.Data.CameraType cameraType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060009A4 token=0x60009A4 RVA=0x4AF41C0");
    }
}
