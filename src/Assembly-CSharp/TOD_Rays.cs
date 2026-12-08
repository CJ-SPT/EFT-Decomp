// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20000C2")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Time of Day/Camera God Rays")]
public class TOD_Rays : TOD_ImageEffect
{
    [Token(Token = "0x20000C3")]
    public enum ResolutionType
    {
        [Token(Token = "0x40003F9")]
        Low,

        [Token(Token = "0x40003FA")]
        Normal,

        [Token(Token = "0x40003FB")]
        High,
    }

    [Token(Token = "0x20000C4")]
    public enum BlendModeType
    {
        [Token(Token = "0x40003FD")]
        Screen,

        [Token(Token = "0x40003FE")]
        Add,
    }

    [Token(Token = "0x40003E4")]
    [FieldOffset(Offset = "0x38")]
    public Shader GodRayShader;

    [Token(Token = "0x40003E5")]
    [FieldOffset(Offset = "0x40")]
    public Shader ScreenClearShader;

    [Token(Token = "0x40003E6")]
    [FieldOffset(Offset = "0x48")]
    public ResolutionType Resolution;

    [Token(Token = "0x40003E7")]
    [FieldOffset(Offset = "0x4C")]
    public BlendModeType BlendMode;

    [Token(Token = "0x40003E8")]
    [FieldOffset(Offset = "0x50")]
    [TOD_Range(0f, 4f)]
    public int BlurIterations;

    [Token(Token = "0x40003E9")]
    [FieldOffset(Offset = "0x54")]
    [TOD_Min(0f)]
    public float BlurRadius;

    [Token(Token = "0x40003EA")]
    [FieldOffset(Offset = "0x58")]
    [TOD_Min(0f)]
    public float Intensity;

    [Token(Token = "0x40003EB")]
    [FieldOffset(Offset = "0x5C")]
    [TOD_Min(0f)]
    public float MaxRadius;

    [Token(Token = "0x40003EC")]
    [FieldOffset(Offset = "0x60")]
    public bool UseDepthTexture;

    [Token(Token = "0x40003ED")]
    [FieldOffset(Offset = "0x68")]
    private Material godRayMaterial;

    [Token(Token = "0x40003EE")]
    [FieldOffset(Offset = "0x70")]
    private Material screenClearMaterial;

    [Token(Token = "0x40003EF")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _blurRadius4;

    [Token(Token = "0x40003F0")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _lightPosition;

    [Token(Token = "0x40003F1")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _lightColor;

    [Token(Token = "0x40003F2")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _colorBuffer;

    [Token(Token = "0x40003F3")]
    private const int PASS_DEPTH = 2;

    [Token(Token = "0x40003F4")]
    private const int PASS_NODEPTH = 3;

    [Token(Token = "0x40003F5")]
    private const int PASS_RADIAL = 1;

    [Token(Token = "0x40003F6")]
    private const int PASS_SCREEN = 0;

    [Token(Token = "0x40003F7")]
    private const int PASS_ADD = 4;

    [Token(Token = "0x6000446")]
    [Address(RVA = "0x7285D0", Offset = "0x726FD0", VA = "0x1807285D0")]
    protected void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000446 token=0x6000446 RVA=0x7285D0");
    }

    [Token(Token = "0x6000447")]
    [Address(RVA = "0x728920", Offset = "0x727320", VA = "0x180728920")]
    protected void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000447 token=0x6000447 RVA=0x728920");
    }

    [Token(Token = "0x6000448")]
    [Address(RVA = "0x728B40", Offset = "0x727540", VA = "0x180728B40")]
    protected void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000448 token=0x6000448 RVA=0x728B40");
    }

    [Token(Token = "0x6000449")]
    [Address(RVA = "0x729710", Offset = "0x728110", VA = "0x180729710")]
    public TOD_Rays()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000449 token=0x6000449 RVA=0x729710");
    }

    [Token(Token = "0x600044A")]
    [Address(RVA = "0x7297C0", Offset = "0x7281C0", VA = "0x1807297C0")]
    static TOD_Rays()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600044A token=0x600044A RVA=0x7297C0");
    }
}
