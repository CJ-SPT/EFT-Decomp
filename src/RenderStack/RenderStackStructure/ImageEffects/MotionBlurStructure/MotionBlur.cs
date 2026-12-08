// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.MotionBlurStructure;

[Token(Token = "0x2000067")]
public class MotionBlur : IImageEffect
{
    [Token(Token = "0x2000068")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400032A")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<MotionBlurSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000324")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int MainTexId;

    [Token(Token = "0x4000325")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int AccumOrigId;

    [Token(Token = "0x4000326")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x4000327")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<MotionBlurSettings> _value;

    [Token(Token = "0x4000328")]
    [FieldOffset(Offset = "0x20")]
    private RenderTexture _accumTexture;

    [Token(Token = "0x4000329")]
    [FieldOffset(Offset = "0x28")]
    private bool _appliedEnabled;

    [Token(Token = "0x1700011E")]
    public VolumeValue<MotionBlurSettings> VolumeValue
    {
        [Token(Token = "0x60002A5")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060002A5 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x1700011F")]
    public bool IsEnabled
    {
        [Token(Token = "0x60002A6")]
        [Address(RVA = "0x4A16AC0", Offset = "0x4A154C0", VA = "0x184A16AC0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002A6 token=0x60002A6 RVA=0x4A16AC0"); }
        [Token(Token = "0x60002A7")]
        [Address(RVA = "0x4A16B10", Offset = "0x4A15510", VA = "0x184A16B10", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002A7 token=0x60002A7 RVA=0x4A16B10"); }
    }

    [Token(Token = "0x60002A8")]
    [Address(RVA = "0x4A16B90", Offset = "0x4A15590", VA = "0x184A16B90")]
    public MotionBlur(ImageEffectContext context, MotionBlurProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002A8 token=0x60002A8 RVA=0x4A16B90");
    }

    [Token(Token = "0x60002A9")]
    [Address(RVA = "0x4A17180", Offset = "0x4A15B80", VA = "0x184A17180", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002A9 token=0x60002A9 RVA=0x4A17180");
    }

    [Token(Token = "0x60002AA")]
    [Address(RVA = "0x4A172C0", Offset = "0x4A15CC0", VA = "0x184A172C0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AA token=0x60002AA RVA=0x4A172C0");
    }

    [Token(Token = "0x60002AB")]
    [Address(RVA = "0x4A174D0", Offset = "0x4A15ED0", VA = "0x184A174D0")]
    private void OnCurrentChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AB token=0x60002AB RVA=0x4A174D0");
    }

    [Token(Token = "0x60002AC")]
    [Address(RVA = "0x4A17570", Offset = "0x4A15F70", VA = "0x184A17570")]
    private void RecreateAccumTex(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AC token=0x60002AC RVA=0x4A17570");
    }

    [Token(Token = "0x60002AD")]
    [Address(RVA = "0x4A178E0", Offset = "0x4A162E0", VA = "0x184A178E0")]
    static MotionBlur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002AD token=0x60002AD RVA=0x4A178E0");
    }
}
