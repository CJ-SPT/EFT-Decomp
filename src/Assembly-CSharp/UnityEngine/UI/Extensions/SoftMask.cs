// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace UnityEngine.UI.Extensions;

[Token(Token = "0x2000FB8")]
[ExecuteInEditMode]
public class SoftMask : MonoBehaviour
{
    [Token(Token = "0x4006223")]
    [FieldOffset(Offset = "0x20")]
    private Material mat;

    [Token(Token = "0x4006224")]
    [FieldOffset(Offset = "0x28")]
    private Canvas canvas;

    [Token(Token = "0x4006225")]
    [FieldOffset(Offset = "0x30")]
    public Shader ImageMaskShader;

    [Token(Token = "0x4006226")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("The area that is to be used as the container.")]
    public RectTransform MaskArea;

    [Token(Token = "0x4006227")]
    [FieldOffset(Offset = "0x40")]
    private RectTransform myRect;

    [Token(Token = "0x4006228")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("A Rect Transform that can be used to scale and move the mask - Does not apply to Text UI Components being masked")]
    public RectTransform maskScalingRect;

    [Token(Token = "0x4006229")]
    [FieldOffset(Offset = "0x50")]
    [Tooltip("Texture to be used to do the soft alpha")]
    public Texture AlphaMask;

    [Token(Token = "0x400622A")]
    [FieldOffset(Offset = "0x58")]
    [Tooltip("At what point to apply the alpha min range 0-1")]
    [Range(0f, 1f)]
    public float CutOff;

    [Token(Token = "0x400622B")]
    [FieldOffset(Offset = "0x5C")]
    [Tooltip("Implement a hard blend based on the Cutoff")]
    public bool HardBlend;

    [Token(Token = "0x400622C")]
    [FieldOffset(Offset = "0x5D")]
    [Tooltip("Flip the masks alpha value")]
    public bool FlipAlphaMask;

    [Token(Token = "0x400622D")]
    [FieldOffset(Offset = "0x5E")]
    [Tooltip("If Mask Scaling Rect is given and this value is true, the area around the mask will not be clipped")]
    public bool DontClipMaskScalingRect;

    [Token(Token = "0x400622E")]
    [FieldOffset(Offset = "0x5F")]
    [Tooltip("If set to true, this mask is applied to all child Graphic objects belonging to this object.")]
    public bool CascadeToALLChildren;

    [Token(Token = "0x400622F")]
    [FieldOffset(Offset = "0x60")]
    private Vector3[] worldCorners;

    [Token(Token = "0x4006230")]
    [FieldOffset(Offset = "0x68")]
    private Vector2 AlphaUV;

    [Token(Token = "0x4006231")]
    [FieldOffset(Offset = "0x70")]
    private Vector2 min;

    [Token(Token = "0x4006232")]
    [FieldOffset(Offset = "0x78")]
    private Vector2 max;

    [Token(Token = "0x4006233")]
    [FieldOffset(Offset = "0x80")]
    private Vector2 p;

    [Token(Token = "0x4006234")]
    [FieldOffset(Offset = "0x88")]
    private Vector2 siz;

    [Token(Token = "0x4006235")]
    [FieldOffset(Offset = "0x90")]
    private Vector2 tp;

    [Token(Token = "0x4006236")]
    [FieldOffset(Offset = "0x98")]
    private bool MaterialNotSupported;

    [Token(Token = "0x4006237")]
    [FieldOffset(Offset = "0x9C")]
    private Rect maskRect;

    [Token(Token = "0x4006238")]
    [FieldOffset(Offset = "0xAC")]
    private Rect contentRect;

    [Token(Token = "0x4006239")]
    [FieldOffset(Offset = "0xBC")]
    private Vector2 centre;

    [Token(Token = "0x400623A")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _hardBlend;

    [Token(Token = "0x400623B")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _min;

    [Token(Token = "0x400623C")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _max;

    [Token(Token = "0x400623D")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _flipAlphaMask;

    [Token(Token = "0x400623E")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _alphaMask;

    [Token(Token = "0x400623F")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _alphaUv;

    [Token(Token = "0x4006240")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _noOuterClip;

    [Token(Token = "0x4006241")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _cutOff;

    [Token(Token = "0x6006A2F")]
    [Address(RVA = "0x2131F30", Offset = "0x2130930", VA = "0x182131F30")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A2F token=0x6006A2F RVA=0x2131F30");
    }

    [Token(Token = "0x6006A30")]
    [Address(RVA = "0x21326C0", Offset = "0x21310C0", VA = "0x1821326C0")]
    private void SetSAM(Transform t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A30 token=0x6006A30 RVA=0x21326C0");
    }

    [Token(Token = "0x6006A31")]
    [Address(RVA = "0x2132940", Offset = "0x2131340", VA = "0x182132940")]
    private void GetCanvas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A31 token=0x6006A31 RVA=0x2132940");
    }

    [Token(Token = "0x6006A32")]
    [Address(RVA = "0x2132C20", Offset = "0x2131620", VA = "0x182132C20")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A32 token=0x6006A32 RVA=0x2132C20");
    }

    [Token(Token = "0x6006A33")]
    [Address(RVA = "0x2132C30", Offset = "0x2131630", VA = "0x182132C30")]
    private void SetMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A33 token=0x6006A33 RVA=0x2132C30");
    }

    [Token(Token = "0x6006A34")]
    [Address(RVA = "0x2133AD0", Offset = "0x21324D0", VA = "0x182133AD0")]
    public SoftMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A34 token=0x6006A34 RVA=0x2133AD0");
    }

    [Token(Token = "0x6006A35")]
    [Address(RVA = "0x2133B70", Offset = "0x2132570", VA = "0x182133B70")]
    static SoftMask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A35 token=0x6006A35 RVA=0x2133B70");
    }
}
