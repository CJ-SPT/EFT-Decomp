// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000088")]
[ExecuteInEditMode]
[AddComponentMenu("Colorful/LED")]
public class CC_Led : CC_Base
{
    [Token(Token = "0x4000236")]
    [FieldOffset(Offset = "0x38")]
    [Range(1f, 255f)]
    public float scale;

    [Token(Token = "0x4000237")]
    [FieldOffset(Offset = "0x3C")]
    [Range(0f, 10f)]
    public float brightness;

    [Token(Token = "0x4000238")]
    [FieldOffset(Offset = "0x40")]
    public bool automaticRatio;

    [Token(Token = "0x4000239")]
    [FieldOffset(Offset = "0x44")]
    public float ratio;

    [Token(Token = "0x400023A")]
    [FieldOffset(Offset = "0x48")]
    public int mode;

    [Token(Token = "0x400023B")]
    [FieldOffset(Offset = "0x50")]
    protected Camera m_Camera;

    [Token(Token = "0x400023C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _scale;

    [Token(Token = "0x400023D")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _ratio;

    [Token(Token = "0x400023E")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _brightness;

    [Token(Token = "0x600036E")]
    [Address(RVA = "0x7168D0", Offset = "0x7152D0", VA = "0x1807168D0", Slot = "5")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600036E token=0x600036E RVA=0x7168D0");
    }

    [Token(Token = "0x600036F")]
    [Address(RVA = "0x716970", Offset = "0x715370", VA = "0x180716970", Slot = "7")]
    protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600036F token=0x600036F RVA=0x716970");
    }

    [Token(Token = "0x6000370")]
    [Address(RVA = "0x716BB0", Offset = "0x7155B0", VA = "0x180716BB0")]
    public CC_Led()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000370 token=0x6000370 RVA=0x716BB0");
    }

    [Token(Token = "0x6000371")]
    [Address(RVA = "0x716C10", Offset = "0x715610", VA = "0x180716C10")]
    static CC_Led()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000371 token=0x6000371 RVA=0x716C10");
    }
}
