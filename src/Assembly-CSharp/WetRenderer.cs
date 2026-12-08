// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000EA0")]
[ExecuteInEditMode]
public sealed class WetRenderer : OnRenderObjectConnector
{
    [Token(Token = "0x4005AA9")]
    [FieldOffset(Offset = "0x20")]
    public Shader WetShader;

    [Token(Token = "0x4005AAA")]
    [FieldOffset(Offset = "0x28")]
    [Range(0f, 1f)]
    public float Intensity;

    [Token(Token = "0x4005AAB")]
    [FieldOffset(Offset = "0x2C")]
    public Color DiffuseColor;

    [Token(Token = "0x4005AAC")]
    [FieldOffset(Offset = "0x3C")]
    public Color SpecColor;

    [Token(Token = "0x4005AAD")]
    [FieldOffset(Offset = "0x4C")]
    public float WetBias;

    [Token(Token = "0x4005AAE")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private static bool WetOffMaskUsed__BackingField;

    [Token(Token = "0x4005AAF")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _wetOffMask;

    [Token(Token = "0x4005AB0")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _intensityId;

    [Token(Token = "0x4005AB1")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _diffuseColorId;

    [Token(Token = "0x4005AB2")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _specColorId;

    [Token(Token = "0x4005AB3")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _biasId;

    [Token(Token = "0x4005AB4")]
    [FieldOffset(Offset = "0x50")]
    private Material _wetMaterial;

    [Token(Token = "0x4005AB5")]
    [FieldOffset(Offset = "0x58")]
    private Mesh _wetMesh;

    [Token(Token = "0x4005AB6")]
    [FieldOffset(Offset = "0x60")]
    private bool _cachedWetOffMaskUsed;

    [Token(Token = "0x4005AB7")]
    [FieldOffset(Offset = "0x68")]
    private readonly RenderTargetIdentifier[] _mrt;

    [Token(Token = "0x4005AB8")]
    [FieldOffset(Offset = "0x70")]
    private readonly CommandBufferManager _cbManager;

    [Token(Token = "0x17000F5E")]
    public static bool WetOffMaskUsed
    {
        [Token(Token = "0x6006379")]
        [Address(RVA = "0x2067160", Offset = "0x2065B60", VA = "0x182067160")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006379 token=0x6006379 RVA=0x2067160"); }
        [Token(Token = "0x600637A")]
        [Address(RVA = "0x20671C0", Offset = "0x2065BC0", VA = "0x1820671C0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600637A token=0x600637A RVA=0x20671C0"); }
    }

    [Token(Token = "0x600637B")]
    [Address(RVA = "0x2067220", Offset = "0x2065C20", VA = "0x182067220")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600637B token=0x600637B RVA=0x2067220");
    }

    [Token(Token = "0x600637C")]
    [Address(RVA = "0x2067230", Offset = "0x2065C30", VA = "0x182067230", Slot = "4")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600637C token=0x600637C RVA=0x2067230");
    }

    [Token(Token = "0x600637D")]
    [Address(RVA = "0x2067340", Offset = "0x2065D40", VA = "0x182067340")]
    private void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600637D token=0x600637D RVA=0x2067340");
    }

    [Token(Token = "0x600637E")]
    [Address(RVA = "0x20673F0", Offset = "0x2065DF0", VA = "0x1820673F0")]
    private void UpdateMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600637E token=0x600637E RVA=0x20673F0");
    }

    [Token(Token = "0x600637F")]
    [Address(RVA = "0x2067610", Offset = "0x2066010", VA = "0x182067610")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600637F token=0x600637F RVA=0x2067610");
    }

    [Token(Token = "0x6006380")]
    [Address(RVA = "0x20676D0", Offset = "0x20660D0", VA = "0x1820676D0", Slot = "6")]
    public override void ManualOnRenderObject(Camera currentCamera)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006380 token=0x6006380 RVA=0x20676D0");
    }

    [Token(Token = "0x6006381")]
    [Address(RVA = "0x2068420", Offset = "0x2066E20", VA = "0x182068420")]
    public void SetDebugRain(bool debug)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006381 token=0x6006381 RVA=0x2068420");
    }

    [Token(Token = "0x6006382")]
    [Address(RVA = "0x20684F0", Offset = "0x2066EF0", VA = "0x1820684F0")]
    private Material GetMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006382 token=0x6006382 RVA=0x20684F0");
    }

    [Token(Token = "0x6006383")]
    [Address(RVA = "0x2068640", Offset = "0x2067040", VA = "0x182068640")]
    private static Mesh CreateQuad()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006383 token=0x6006383 RVA=0x2068640");
    }

    [Token(Token = "0x6006384")]
    [Address(RVA = "0x2068A50", Offset = "0x2067450", VA = "0x182068A50", Slot = "5")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006384 token=0x6006384 RVA=0x2068A50");
    }

    [Token(Token = "0x6006385")]
    [Address(RVA = "0x2068B30", Offset = "0x2067530", VA = "0x182068B30")]
    public WetRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006385 token=0x6006385 RVA=0x2068B30");
    }

    [Token(Token = "0x6006386")]
    [Address(RVA = "0x2068D70", Offset = "0x2067770", VA = "0x182068D70")]
    static WetRenderer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006386 token=0x6006386 RVA=0x2068D70");
    }
}
