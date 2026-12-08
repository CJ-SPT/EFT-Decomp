// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000E49")]
public class MotionBlurController
{
    [Token(Token = "0x4005794")]
    [FieldOffset(Offset = "0x10")]
    private ThermalVision _thermalVision;

    [Token(Token = "0x4005795")]
    [FieldOffset(Offset = "0x18")]
    private Material _material;

    [Token(Token = "0x4005796")]
    [FieldOffset(Offset = "0x20")]
    private RenderTexture accumTexture;

    [Token(Token = "0x4005797")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool IsNeedClear__BackingField;

    [Token(Token = "0x4005798")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _mainTex;

    [Token(Token = "0x4005799")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _accumOrig;

    [Token(Token = "0x17000EFA")]
    public bool IsNeedClear
    {
        [Token(Token = "0x600611E")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600611E nativeRVA=0x90B210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsNeedClear__BackingField;
        }
        [Token(Token = "0x600611F")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600611F nativeRVA=0x90B200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsNeedClear__BackingField = value;
        }
    }

    [Token(Token = "0x6006120")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public MotionBlurController(ThermalVision thermalVision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006120 token=0x6006120 RVA=0x700780");
    }

    [Token(Token = "0x6006121")]
    [Address(RVA = "0x202B5F0", Offset = "0x2029FF0", VA = "0x18202B5F0")]
    public void UpdateTexture(CommandBuffer commandBuffer, Camera camera, SSAA ssaa, RenderTargetIdentifier cameraTarget)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006121 token=0x6006121 RVA=0x202B5F0");
    }

    [Token(Token = "0x6006122")]
    [Address(RVA = "0x202BF90", Offset = "0x202A990", VA = "0x18202BF90")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006122 token=0x6006122 RVA=0x202BF90");
    }

    [Token(Token = "0x6006123")]
    [Address(RVA = "0x202C070", Offset = "0x202AA70", VA = "0x18202C070")]
    private Material GetMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006123 token=0x6006123 RVA=0x202C070");
    }

    [Token(Token = "0x6006124")]
    [Address(RVA = "0x202C200", Offset = "0x202AC00", VA = "0x18202C200")]
    static MotionBlurController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006124 token=0x6006124 RVA=0x202C200");
    }
}
