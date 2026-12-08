// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ScopeMaskRenderingStructure;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.CrosshairEffectStructure;

[Token(Token = "0x20000AB")]
public class CrosshairEffect : ICrosshairEffect, IImageEffect
{
    [Token(Token = "0x4000562")]
    [FieldOffset(Offset = "0x10")]
    private readonly CrosshairEffectProfile _profile;

    [Token(Token = "0x4000563")]
    [FieldOffset(Offset = "0x18")]
    private readonly MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x4000564")]
    [FieldOffset(Offset = "0x20")]
    private readonly Material _material;

    [Token(Token = "0x4000565")]
    [FieldOffset(Offset = "0x28")]
    private IOpticSight _opticSight;

    [Token(Token = "0x4000566")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x17000214")]
    public bool IsEnabled
    {
        [Token(Token = "0x60004BD")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0", Slot = "5")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060004BD nativeRVA=0x70EAC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60004BE")]
        [Address(RVA = "0x75CC60", Offset = "0x75B660", VA = "0x18075CC60", Slot = "6")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060004BE nativeRVA=0x75CC60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x60004BF")]
    [Address(RVA = "0x4A9FE50", Offset = "0x4A9E850", VA = "0x184A9FE50")]
    public CrosshairEffect(CrosshairEffectProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004BF token=0x60004BF RVA=0x4A9FE50");
    }

    [Token(Token = "0x60004C0")]
    [Address(RVA = "0x4AA0050", Offset = "0x4A9EA50", VA = "0x184AA0050", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004C0 token=0x60004C0 RVA=0x4AA0050");
    }

    [Token(Token = "0x60004C1")]
    [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0", Slot = "4")]
    public void SetOpticSight(IOpticSight opticSight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004C1 token=0x60004C1 RVA=0x7246B0");
    }

    [Token(Token = "0x60004C2")]
    [Address(RVA = "0x4AA00B0", Offset = "0x4A9EAB0", VA = "0x184AA00B0", Slot = "7")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004C2 token=0x60004C2 RVA=0x4AA00B0");
    }

    [Token(Token = "0x60004C3")]
    [Address(RVA = "0x4AA0390", Offset = "0x4A9ED90", VA = "0x184AA0390")]
    private RenderResult RenderOptic(ImageEffectContext context, IOpticSight sight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004C3 token=0x60004C3 RVA=0x4AA0390");
    }

    [Token(Token = "0x60004C4")]
    [Address(RVA = "0x4AA08A0", Offset = "0x4A9F2A0", VA = "0x184AA08A0")]
    private RenderResult RenderCollimator(ImageEffectContext context, IOpticSight sight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004C4 token=0x60004C4 RVA=0x4AA08A0");
    }

    [Token(Token = "0x60004C5")]
    [Address(RVA = "0x4AA0A70", Offset = "0x4A9F470", VA = "0x184AA0A70")]
    private void BeginDraw(ImageEffectContext context, Renderer renderer, float depthBias)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004C5 token=0x60004C5 RVA=0x4AA0A70");
    }

    [Token(Token = "0x60004C6")]
    [Address(RVA = "0x4AA0D10", Offset = "0x4A9F710", VA = "0x184AA0D10")]
    private void DrawAdjustableOpticCrosshair(ImageEffectContext context, Renderer renderer, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004C6 token=0x60004C6 RVA=0x4AA0D10");
    }

    [Token(Token = "0x60004C7")]
    [Address(RVA = "0x4AA0E30", Offset = "0x4A9F830", VA = "0x184AA0E30")]
    private void DrawOpticCrosshair(ImageEffectContext context, Mesh mesh, Renderer renderer, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004C7 token=0x60004C7 RVA=0x4AA0E30");
    }

    [Token(Token = "0x60004C8")]
    [Address(RVA = "0x4AA1070", Offset = "0x4A9FA70", VA = "0x184AA1070")]
    private void DrawCollimatorCrosshair(ImageEffectContext context, Mesh mesh, Renderer renderer, Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004C8 token=0x60004C8 RVA=0x4AA1070");
    }

    [Token(Token = "0x60004C9")]
    [Address(RVA = "0x4AA1320", Offset = "0x4A9FD20", VA = "0x184AA1320")]
    private void CopyOpticProperties(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004C9 token=0x60004C9 RVA=0x4AA1320");
    }

    [Token(Token = "0x60004CA")]
    [Address(RVA = "0x4AA1420", Offset = "0x4A9FE20", VA = "0x184AA1420")]
    private void SetAdjustableProjectionMatrices(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060004CA token=0x60004CA RVA=0x4AA1420");
    }
}
