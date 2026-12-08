// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ThermalVisionStructure.Controllers;

[Token(Token = "0x2000142")]
public class MotionBlurController
{
    [Token(Token = "0x40009FC")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _mainTex;

    [Token(Token = "0x40009FD")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _accumOrig;

    [Token(Token = "0x40009FE")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x40009FF")]
    [FieldOffset(Offset = "0x18")]
    private RenderTexture _accumTexture;

    [Token(Token = "0x4000A00")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool IsNeedClear__BackingField;

    [Token(Token = "0x170003BE")]
    public bool IsNeedClear
    {
        [Token(Token = "0x60008C1")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060008C1 nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsNeedClear__BackingField;
        }
        [Token(Token = "0x60008C2")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060008C2 nativeRVA=0x6C3760.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsNeedClear__BackingField = value;
        }
    }

    [Token(Token = "0x60008C3")]
    [Address(RVA = "0x4AE3730", Offset = "0x4AE2130", VA = "0x184AE3730")]
    public MotionBlurController(MotionBlurUtilities utilities)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C3 token=0x60008C3 RVA=0x4AE3730");
    }

    [Token(Token = "0x60008C4")]
    [Address(RVA = "0x4AE3800", Offset = "0x4AE2200", VA = "0x184AE3800")]
    public void UpdateTexture(
        CommandBuffer commandBuffer,
        Vector2Int targetSize,
        RenderTargetIdentifier cameraTarget,
        MotionBlurParameters parameters
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C4 token=0x60008C4 RVA=0x4AE3800");
    }

    [Token(Token = "0x60008C5")]
    [Address(RVA = "0x4AE3CA0", Offset = "0x4AE26A0", VA = "0x184AE3CA0")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C5 token=0x60008C5 RVA=0x4AE3CA0");
    }

    [Token(Token = "0x60008C6")]
    [Address(RVA = "0x4AE3D10", Offset = "0x4AE2710", VA = "0x184AE3D10")]
    static MotionBlurController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060008C6 token=0x60008C6 RVA=0x4AE3D10");
    }
}
