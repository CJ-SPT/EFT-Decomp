// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.HitImpactStructure;

[Token(Token = "0x2000074")]
public class HitImpact : IImageEffect
{
    [Token(Token = "0x4000362")]
    [FieldOffset(Offset = "0x10")]
    private Material _material;

    [Token(Token = "0x4000363")]
    [FieldOffset(Offset = "0x18")]
    private RenderTexture _tmpTex;

    [Token(Token = "0x4000364")]
    [FieldOffset(Offset = "0x20")]
    private RenderTexture _finalTex;

    [Token(Token = "0x4000365")]
    [FieldOffset(Offset = "0x28")]
    public Vector4[] ScreenCoordsArray;

    [Token(Token = "0x4000366")]
    [FieldOffset(Offset = "0x30")]
    public float[] ShadeTransparentArray;

    [Token(Token = "0x4000367")]
    [FieldOffset(Offset = "0x38")]
    public bool IsAnyActive;

    [Token(Token = "0x4000368")]
    [FieldOffset(Offset = "0x40")]
    private readonly HitImpactProfile _profile;

    [Token(Token = "0x4000369")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ShadePowerId;

    [Token(Token = "0x400036A")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int EffectColorId;

    [Token(Token = "0x400036B")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int EffectWidthId;

    [Token(Token = "0x400036C")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int FeatherId;

    [Token(Token = "0x400036D")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int EdgeSmoothWidthId;

    [Token(Token = "0x400036E")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int InsectPxId;

    [Token(Token = "0x400036F")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int RadiusPxId;

    [Token(Token = "0x4000370")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int ScreenCoordsId;

    [Token(Token = "0x4000371")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int ShadeTransparentId;

    [Token(Token = "0x4000372")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x1700013D")]
    public bool IsEnabled
    {
        [Token(Token = "0x60002F5")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060002F5 nativeRVA=0x751BB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60002F6")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060002F6 nativeRVA=0x751BC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x1700013E")]
    public HitImpactProfile Profile
    {
        [Token(Token = "0x60002F7")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x060002F7 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._profile;
        }
    }

    [Token(Token = "0x60002F8")]
    [Address(RVA = "0x4A1A1E0", Offset = "0x4A18BE0", VA = "0x184A1A1E0")]
    public HitImpact(HitImpactProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F8 token=0x60002F8 RVA=0x4A1A1E0");
    }

    [Token(Token = "0x60002F9")]
    [Address(RVA = "0x4A1A330", Offset = "0x4A18D30", VA = "0x184A1A330", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002F9 token=0x60002F9 RVA=0x4A1A330");
    }

    [Token(Token = "0x60002FA")]
    [Address(RVA = "0x4A1A680", Offset = "0x4A19080", VA = "0x184A1A680", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002FA token=0x60002FA RVA=0x4A1A680");
    }

    [Token(Token = "0x60002FB")]
    [Address(RVA = "0x4A1A6E0", Offset = "0x4A190E0", VA = "0x184A1A6E0")]
    static HitImpact()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002FB token=0x60002FB RVA=0x4A1A6E0");
    }
}
