// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImageEffects.BloomStructure;

[Token(Token = "0x20000C2")]
public class Bloom : IImageEffect
{
    [Token(Token = "0x20000C3")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40005FA")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<BloomSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40005F0")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int OffsetsId;

    [Token(Token = "0x40005F1")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int IntensityId;

    [Token(Token = "0x40005F2")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int ColorBufferId;

    [Token(Token = "0x40005F3")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int ThresholdId;

    [Token(Token = "0x40005F4")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int UseSrcAlphaAsMaskId;

    [Token(Token = "0x40005F5")]
    [FieldOffset(Offset = "0x10")]
    private readonly BloomProfile _profile;

    [Token(Token = "0x40005F6")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<BloomSettings> _value;

    [Token(Token = "0x40005F7")]
    [FieldOffset(Offset = "0x20")]
    private readonly Material _separableBlurMaterial;

    [Token(Token = "0x40005F8")]
    [FieldOffset(Offset = "0x28")]
    private readonly Material _screenBlend;

    [Token(Token = "0x40005F9")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _brightPassFilterMaterial;

    [Token(Token = "0x17000246")]
    public VolumeValue<BloomSettings> VolumeValue
    {
        [Token(Token = "0x600053F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600053F nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000247")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000540")]
        [Address(RVA = "0x4AA8490", Offset = "0x4AA6E90", VA = "0x184AA8490", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000540 token=0x6000540 RVA=0x4AA8490"); }
        [Token(Token = "0x6000541")]
        [Address(RVA = "0x4AA84E0", Offset = "0x4AA6EE0", VA = "0x184AA84E0", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000541 token=0x6000541 RVA=0x4AA84E0"); }
    }

    [Token(Token = "0x6000542")]
    [Address(RVA = "0x4AA8620", Offset = "0x4AA7020", VA = "0x184AA8620")]
    public Bloom(ImageEffectContext context, BloomProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000542 token=0x6000542 RVA=0x4AA8620");
    }

    [Token(Token = "0x6000543")]
    [Address(RVA = "0x4AA8C20", Offset = "0x4AA7620", VA = "0x184AA8C20", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000543 token=0x6000543 RVA=0x4AA8C20");
    }

    [Token(Token = "0x6000544")]
    [Address(RVA = "0x4AA8D70", Offset = "0x4AA7770", VA = "0x184AA8D70", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000544 token=0x6000544 RVA=0x4AA8D70");
    }

    [Token(Token = "0x6000545")]
    [Address(RVA = "0x4AA9D40", Offset = "0x4AA8740", VA = "0x184AA9D40")]
    private void BrightFilter(
        float threshold,
        bool useHdr,
        RenderTargetIdentifier from,
        RenderTargetIdentifier to,
        CommandBuffer commandBuffer
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000545 token=0x6000545 RVA=0x4AA9D40");
    }

    [Token(Token = "0x6000546")]
    [Address(RVA = "0x4AA9EE0", Offset = "0x4AA88E0", VA = "0x184AA9EE0")]
    static Bloom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000546 token=0x6000546 RVA=0x4AA9EE0");
    }
}
