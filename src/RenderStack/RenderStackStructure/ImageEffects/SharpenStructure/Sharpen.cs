// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.SharpenStructure;

[Token(Token = "0x2000052")]
public class Sharpen : IImageEffect
{
    [Token(Token = "0x2000053")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400024C")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<SharpenSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000246")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int PxId;

    [Token(Token = "0x4000247")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int PyId;

    [Token(Token = "0x4000248")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int StrengthId;

    [Token(Token = "0x4000249")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int ClampId;

    [Token(Token = "0x400024A")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x400024B")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<SharpenSettings> _value;

    [Token(Token = "0x170000BF")]
    public VolumeValue<SharpenSettings> VolumeValue
    {
        [Token(Token = "0x60001CE")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060001CE nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x170000C0")]
    public bool IsEnabled
    {
        [Token(Token = "0x60001CF")]
        [Address(RVA = "0x4A0D210", Offset = "0x4A0BC10", VA = "0x184A0D210", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001CF token=0x60001CF RVA=0x4A0D210"); }
        [Token(Token = "0x60001D0")]
        [Address(RVA = "0x4A0D260", Offset = "0x4A0BC60", VA = "0x184A0D260", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001D0 token=0x60001D0 RVA=0x4A0D260"); }
    }

    [Token(Token = "0x60001D1")]
    [Address(RVA = "0x4A0D2F0", Offset = "0x4A0BCF0", VA = "0x184A0D2F0")]
    public Sharpen(ImageEffectContext context, SharpenProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001D1 token=0x60001D1 RVA=0x4A0D2F0");
    }

    [Token(Token = "0x60001D2")]
    [Address(RVA = "0x4A0D7B0", Offset = "0x4A0C1B0", VA = "0x184A0D7B0", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001D2 token=0x60001D2 RVA=0x4A0D7B0");
    }

    [Token(Token = "0x60001D3")]
    [Address(RVA = "0x4A0D8E0", Offset = "0x4A0C2E0", VA = "0x184A0D8E0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001D3 token=0x60001D3 RVA=0x4A0D8E0");
    }

    [Token(Token = "0x60001D4")]
    [Address(RVA = "0x4A0DB70", Offset = "0x4A0C570", VA = "0x184A0DB70")]
    static Sharpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060001D4 token=0x60001D4 RVA=0x4A0DB70");
    }
}
