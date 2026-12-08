// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.TonemappingStructure;

[Token(Token = "0x2000049")]
public class Tonemapping : IImageEffect
{
    [Token(Token = "0x200004A")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4000203")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<TonemappingSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40001FC")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ToneParamsId;

    [Token(Token = "0x40001FD")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int SecondaryToneParamsId;

    [Token(Token = "0x40001FE")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int ShadowToneParamsId;

    [Token(Token = "0x40001FF")]
    [FieldOffset(Offset = "0x10")]
    private readonly TonemappingProfile _profile;

    [Token(Token = "0x4000200")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<TonemappingSettings> _value;

    [Token(Token = "0x4000201")]
    [FieldOffset(Offset = "0x20")]
    private readonly Material _material;

    [Token(Token = "0x4000202")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Vector3 Values__BackingField;

    [Token(Token = "0x1700009B")]
    public VolumeValue<TonemappingSettings> VolumeValue
    {
        [Token(Token = "0x600018B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600018B nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x1700009C")]
    public bool IsEnabled
    {
        [Token(Token = "0x600018C")]
        [Address(RVA = "0x4A0A7C0", Offset = "0x4A091C0", VA = "0x184A0A7C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600018C token=0x600018C RVA=0x4A0A7C0"); }
        [Token(Token = "0x600018D")]
        [Address(RVA = "0x4A0A810", Offset = "0x4A09210", VA = "0x184A0A810", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600018D token=0x600018D RVA=0x4A0A810"); }
    }

    [Token(Token = "0x1700009D")]
    public Vector3 Values
    {
        [Token(Token = "0x600018E")]
        [Address(RVA = "0xDC7230", Offset = "0xDC5C30", VA = "0x180DC7230")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600018E token=0x600018E RVA=0xDC7230"); }
        [Token(Token = "0x600018F")]
        [Address(RVA = "0x1221C70", Offset = "0x1220670", VA = "0x181221C70")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600018F token=0x600018F RVA=0x1221C70"); }
    }

    [Token(Token = "0x6000190")]
    [Address(RVA = "0x4A0A980", Offset = "0x4A09380", VA = "0x184A0A980")]
    public Tonemapping(ImageEffectContext context, TonemappingProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000190 token=0x6000190 RVA=0x4A0A980");
    }

    [Token(Token = "0x6000191")]
    [Address(RVA = "0x4A0AE90", Offset = "0x4A09890", VA = "0x184A0AE90", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000191 token=0x6000191 RVA=0x4A0AE90");
    }

    [Token(Token = "0x6000192")]
    [Address(RVA = "0x4A0AFC0", Offset = "0x4A099C0", VA = "0x184A0AFC0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000192 token=0x6000192 RVA=0x4A0AFC0");
    }

    [Token(Token = "0x6000193")]
    [Address(RVA = "0x4A0B340", Offset = "0x4A09D40", VA = "0x184A0B340")]
    private void ApplyMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000193 token=0x6000193 RVA=0x4A0B340");
    }

    [Token(Token = "0x6000194")]
    [Address(RVA = "0x4A0B460", Offset = "0x4A09E60", VA = "0x184A0B460")]
    static Tonemapping()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000194 token=0x6000194 RVA=0x4A0B460");
    }
}
