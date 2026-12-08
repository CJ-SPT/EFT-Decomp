// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.WiggleStructure;

[Token(Token = "0x2000024")]
public class Wiggle : IImageEffect
{
    [Token(Token = "0x40000AD")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int TimerId;

    [Token(Token = "0x40000AE")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int ScaleId;

    [Token(Token = "0x40000AF")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int StrId;

    [Token(Token = "0x40000B0")]
    [FieldOffset(Offset = "0x10")]
    private readonly WiggleProfile _profile;

    [Token(Token = "0x40000B1")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x40000B2")]
    [FieldOffset(Offset = "0x20")]
    private float _timer;

    [Token(Token = "0x40000B3")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x40000B4")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float Strength__BackingField;

    [Token(Token = "0x40000B5")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float Speed__BackingField;

    [Token(Token = "0x40000B6")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float Scale__BackingField;

    [Token(Token = "0x17000035")]
    public bool IsEnabled
    {
        [Token(Token = "0x600009E")]
        [Address(RVA = "0x6C3560", Offset = "0x6C1F60", VA = "0x1806C3560", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600009E nativeRVA=0x6C3560.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x600009F")]
        [Address(RVA = "0x6C3570", Offset = "0x6C1F70", VA = "0x1806C3570", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600009F nativeRVA=0x6C3570.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000036")]
    public float Strength
    {
        [Token(Token = "0x60000A0")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060000A0 nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Strength__BackingField;
        }
        [Token(Token = "0x60000A1")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060000A1 nativeRVA=0x8BCB60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Strength__BackingField = value;
        }
    }

    [Token(Token = "0x17000037")]
    public float Speed
    {
        [Token(Token = "0x60000A2")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060000A2 nativeRVA=0x8E9200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Speed__BackingField;
        }
        [Token(Token = "0x60000A3")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060000A3 nativeRVA=0x8E9210.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Speed__BackingField = value;
        }
    }

    [Token(Token = "0x17000038")]
    public float Scale
    {
        [Token(Token = "0x60000A4")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060000A4 nativeRVA=0x8AF510.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Scale__BackingField;
        }
        [Token(Token = "0x60000A5")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060000A5 nativeRVA=0x8AF520.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Scale__BackingField = value;
        }
    }

    [Token(Token = "0x60000A6")]
    [Address(RVA = "0x49F89A0", Offset = "0x49F73A0", VA = "0x1849F89A0")]
    public Wiggle(WiggleProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A6 token=0x60000A6 RVA=0x49F89A0");
    }

    [Token(Token = "0x60000A7")]
    [Address(RVA = "0x49F8B10", Offset = "0x49F7510", VA = "0x1849F8B10", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A7 token=0x60000A7 RVA=0x49F8B10");
    }

    [Token(Token = "0x60000A8")]
    [Address(RVA = "0x49F8B70", Offset = "0x49F7570", VA = "0x1849F8B70", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A8 token=0x60000A8 RVA=0x49F8B70");
    }

    [Token(Token = "0x60000A9")]
    [Address(RVA = "0x49F8DB0", Offset = "0x49F77B0", VA = "0x1849F8DB0")]
    static Wiggle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A9 token=0x60000A9 RVA=0x49F8DB0");
    }
}
