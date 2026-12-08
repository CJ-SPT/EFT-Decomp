// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using ChartAndGraph;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20000CB")]
public class BillboardText : MonoBehaviour
{
    [Token(Token = "0x40004A4")]
    [FieldOffset(Offset = "0x20")]
    private RectTransform mRect;

    [Token(Token = "0x40004A5")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Text UIText__BackingField;

    [Token(Token = "0x40004A6")]
    [FieldOffset(Offset = "0x30")]
    internal TextDirection Direction;

    [Token(Token = "0x40004A7")]
    [FieldOffset(Offset = "0x38")]
    public RectTransform RectTransformOverride;

    [Token(Token = "0x40004A8")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private object UserData__BackingField;

    [NonSerialized]
    [Token(Token = "0x40004A9")]
    [FieldOffset(Offset = "0x48")]
    public float Scale;

    [Token(Token = "0x40004AA")]
    [FieldOffset(Offset = "0x4C")]
    public bool parentSet;

    [Token(Token = "0x40004AB")]
    [FieldOffset(Offset = "0x50")]
    public RectTransform parent;

    [Token(Token = "0x40004AC")]
    [FieldOffset(Offset = "0x58")]
    public bool Recycled;

    [Token(Token = "0x40004AD")]
    [FieldOffset(Offset = "0x60")]
    private CanvasRenderer[] mRenderers;

    [Token(Token = "0x170001B9")]
    public Text UIText
    {
        [Token(Token = "0x6000540")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000540 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UIText__BackingField;
        }
        [Token(Token = "0x6000541")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000541 token=0x6000541 RVA=0x7246B0"); }
    }

    [Token(Token = "0x170001BA")]
    public object UserData
    {
        [Token(Token = "0x6000542")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000542 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UserData__BackingField;
        }
        [Token(Token = "0x6000543")]
        [Address(RVA = "0x7397B0", Offset = "0x7381B0", VA = "0x1807397B0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000543 token=0x6000543 RVA=0x7397B0"); }
    }

    [Token(Token = "0x170001BB")]
    public RectTransform Rect
    {
        [Token(Token = "0x6000545")]
        [Address(RVA = "0x739A70", Offset = "0x738470", VA = "0x180739A70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000545 token=0x6000545 RVA=0x739A70"); }
    }

    [Token(Token = "0x6000544")]
    [Address(RVA = "0x739810", Offset = "0x738210", VA = "0x180739810")]
    public void SetVisible(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000544 token=0x6000544 RVA=0x739810");
    }

    [Token(Token = "0x6000546")]
    [Address(RVA = "0x739CC0", Offset = "0x7386C0", VA = "0x180739CC0")]
    public BillboardText()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000546 token=0x6000546 RVA=0x739CC0");
    }
}
