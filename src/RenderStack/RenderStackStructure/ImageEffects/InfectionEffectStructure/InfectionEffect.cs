// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.InfectionEffectStructure;

[Token(Token = "0x2000070")]
public class InfectionEffect : IImageEffect
{
    [Token(Token = "0x400034F")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int MaskAreaId;

    [Token(Token = "0x4000350")]
    [FieldOffset(Offset = "0x10")]
    private readonly InfectionEffectProfile _profile;

    [Token(Token = "0x4000351")]
    [FieldOffset(Offset = "0x18")]
    private Vector4 _maskArea;

    [Token(Token = "0x4000352")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x4000353")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float EffectValue__BackingField;

    [Token(Token = "0x17000131")]
    public bool IsEnabled
    {
        [Token(Token = "0x60002DA")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060002DA nativeRVA=0x90B210.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60002DB")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060002DB nativeRVA=0x90B200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000132")]
    public float EffectValue
    {
        [Token(Token = "0x60002DC")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060002DC nativeRVA=0x8E9200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.EffectValue__BackingField;
        }
        [Token(Token = "0x60002DD")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060002DD nativeRVA=0x8E9210.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.EffectValue__BackingField = value;
        }
    }

    [Token(Token = "0x60002DE")]
    [Address(RVA = "0x4A19620", Offset = "0x4A18020", VA = "0x184A19620")]
    public InfectionEffect(InfectionEffectProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002DE token=0x60002DE RVA=0x4A19620");
    }

    [Token(Token = "0x60002DF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002DF token=0x60002DF RVA=0x6C2000");
    }

    [Token(Token = "0x60002E0")]
    [Address(RVA = "0x4A196A0", Offset = "0x4A180A0", VA = "0x184A196A0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E0 token=0x60002E0 RVA=0x4A196A0");
    }

    [Token(Token = "0x60002E1")]
    [Address(RVA = "0x4A19930", Offset = "0x4A18330", VA = "0x184A19930")]
    static InfectionEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060002E1 token=0x60002E1 RVA=0x4A19930");
    }
}
