// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E92")]
[ExecuteInEditMode]
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/ScreenWater")]
public class ScreenWater : MonoBehaviour, IScreenWater
{
    [Token(Token = "0x4005A01")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private float Intensity__BackingField;

    [Token(Token = "0x4005A02")]
    [FieldOffset(Offset = "0x28")]
    public Shader shaderRGB;

    [Token(Token = "0x4005A03")]
    [FieldOffset(Offset = "0x30")]
    public float _distortionCooldownTime;

    [Token(Token = "0x4005A04")]
    [FieldOffset(Offset = "0x38")]
    public Texture2D WaterFlows;

    [Token(Token = "0x4005A05")]
    [FieldOffset(Offset = "0x40")]
    public Texture2D WaterMask;

    [Token(Token = "0x4005A06")]
    [FieldOffset(Offset = "0x48")]
    public Texture2D WetScreen;

    [Token(Token = "0x4005A07")]
    [FieldOffset(Offset = "0x50")]
    public float Speed;

    [Token(Token = "0x4005A08")]
    [FieldOffset(Offset = "0x54")]
    public float InitialIntensity;

    [Token(Token = "0x4005A09")]
    [FieldOffset(Offset = "0x58")]
    private Material m_MaterialRGB;

    [Token(Token = "0x4005A0A")]
    [FieldOffset(Offset = "0x60")]
    private float _distortionAmount;

    [Token(Token = "0x4005A0B")]
    [FieldOffset(Offset = "0x68")]
    private SSAAPropagator _ssaaPropagator;

    [Token(Token = "0x4005A0C")]
    [FieldOffset(Offset = "0x70")]
    private bool _hasGlases;

    [Token(Token = "0x4005A0D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _splat;

    [Token(Token = "0x4005A0E")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _flow;

    [Token(Token = "0x4005A0F")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _water;

    [Token(Token = "0x4005A10")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _speed;

    [Token(Token = "0x4005A11")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _intens;

    [Token(Token = "0x17000F4F")]
    public float Intensity
    {
        [Token(Token = "0x600630F")]
        [Address(RVA = "0x7D5CA0", Offset = "0x7D46A0", VA = "0x1807D5CA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600630F nativeRVA=0x7D5CA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Intensity__BackingField;
        }
        [Token(Token = "0x6006310")]
        [Address(RVA = "0x7D5CB0", Offset = "0x7D46B0", VA = "0x1807D5CB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06006310 nativeRVA=0x7D5CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Intensity__BackingField = value;
        }
    }

    [Token(Token = "0x17000F50")]
    public bool IsEnabled
    {
        [Token(Token = "0x6006311")]
        [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006311 token=0x6006311 RVA=0x8209B0"); }
        [Token(Token = "0x6006312")]
        [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006312 token=0x6006312 RVA=0x820A50"); }
    }

    [Token(Token = "0x17000F51")]
    protected Material material
    {
        [Token(Token = "0x6006315")]
        [Address(RVA = "0x205E710", Offset = "0x205D110", VA = "0x18205E710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006315 token=0x6006315 RVA=0x205E710"); }
    }

    [Token(Token = "0x6006313")]
    [Address(RVA = "0x205E540", Offset = "0x205CF40", VA = "0x18205E540")]
    protected void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006313 token=0x6006313 RVA=0x205E540");
    }

    [Token(Token = "0x6006314")]
    [Address(RVA = "0x205E5D0", Offset = "0x205CFD0", VA = "0x18205E5D0")]
    protected void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006314 token=0x6006314 RVA=0x205E5D0");
    }

    [Token(Token = "0x6006316")]
    [Address(RVA = "0x205E890", Offset = "0x205D290", VA = "0x18205E890")]
    protected void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006316 token=0x6006316 RVA=0x205E890");
    }

    [Token(Token = "0x6006317")]
    [Address(RVA = "0x205E9C0", Offset = "0x205D3C0", VA = "0x18205E9C0")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006317 token=0x6006317 RVA=0x205E9C0");
    }

    [Token(Token = "0x6006318")]
    [Address(RVA = "0x205EF70", Offset = "0x205D970", VA = "0x18205EF70", Slot = "9")]
    public void SetIntensity(float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006318 token=0x6006318 RVA=0x205EF70");
    }

    [Token(Token = "0x6006319")]
    [Address(RVA = "0xE7E6E0", Offset = "0xE7D0E0", VA = "0x180E7E6E0", Slot = "7")]
    public void SetInitialIntensity(float intensity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006319 token=0x6006319 RVA=0xE7E6E0");
    }

    [Token(Token = "0x600631A")]
    [Address(RVA = "0x8A9140", Offset = "0x8A7B40", VA = "0x1808A9140", Slot = "8")]
    public void SetSpeed(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600631A token=0x600631A RVA=0x8A9140");
    }

    [Token(Token = "0x600631B")]
    [Address(RVA = "0xE26990", Offset = "0xE25390", VA = "0x180E26990", Slot = "6")]
    public void ChangeGlassesState(bool hasGlases)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600631B token=0x600631B RVA=0xE26990");
    }

    [Token(Token = "0x600631C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public void ChangeUnderRainState(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600631C token=0x600631C RVA=0x6C2000");
    }

    [Token(Token = "0x600631D")]
    [Address(RVA = "0x205EF90", Offset = "0x205D990", VA = "0x18205EF90")]
    public ScreenWater()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600631D token=0x600631D RVA=0x205EF90");
    }

    [Token(Token = "0x600631E")]
    [Address(RVA = "0x205EFF0", Offset = "0x205D9F0", VA = "0x18205EFF0")]
    static ScreenWater()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600631E token=0x600631E RVA=0x205EFF0");
    }
}
