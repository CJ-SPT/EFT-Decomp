// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C6F")]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class PixelPerfectSpriteScaler : UIBehaviour
{
    [Token(Token = "0x2003C70")]
    [Flags]
    private enum EScaleSide
    {
        [Token(Token = "0x401387B")]
        Top = 1,

        [Token(Token = "0x401387C")]
        Left = 2,

        [Token(Token = "0x401387D")]
        Bottom = 4,

        [Token(Token = "0x401387E")]
        Right = 8,

        [Token(Token = "0x401387F")]
        All = Top | Left | Bottom | Right,
    }

    [Token(Token = "0x4013875")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private EScaleSide _sidesToScale;

    [Token(Token = "0x4013876")]
    [FieldOffset(Offset = "0x28")]
    private Image _image;

    [Token(Token = "0x4013877")]
    [FieldOffset(Offset = "0x30")]
    private RectTransform _rectTransform;

    [Token(Token = "0x4013878")]
    [FieldOffset(Offset = "0x38")]
    private Vector2 _defaultOffsetMin;

    [Token(Token = "0x4013879")]
    [FieldOffset(Offset = "0x40")]
    private Vector2 _defaultOffsetMax;

    [Token(Token = "0x6016FAD")]
    [Address(RVA = "0x174B490", Offset = "0x1749E90", VA = "0x18174B490", Slot = "4")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FAD token=0x6016FAD RVA=0x174B490");
    }

    [Token(Token = "0x6016FAE")]
    [Address(RVA = "0x174B820", Offset = "0x174A220", VA = "0x18174B820", Slot = "5")]
    protected override void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FAE token=0x6016FAE RVA=0x174B820");
    }

    [Token(Token = "0x6016FAF")]
    [Address(RVA = "0x174B8D0", Offset = "0x174A2D0", VA = "0x18174B8D0", Slot = "7")]
    protected override void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FAF token=0x6016FAF RVA=0x174B8D0");
    }

    [Token(Token = "0x6016FB0")]
    [Address(RVA = "0x174B970", Offset = "0x174A370", VA = "0x18174B970")]
    private void ScreenSizeUpdateHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FB0 token=0x6016FB0 RVA=0x174B970");
    }

    [Token(Token = "0x6016FB1")]
    [Address(RVA = "0x174B980", Offset = "0x174A380", VA = "0x18174B980")]
    private void UpdateScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FB1 token=0x6016FB1 RVA=0x174B980");
    }

    [Token(Token = "0x6016FB2")]
    [Address(RVA = "0x174BD10", Offset = "0x174A710", VA = "0x18174BD10")]
    public PixelPerfectSpriteScaler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016FB2 token=0x6016FB2 RVA=0x174BD10");
    }
}
