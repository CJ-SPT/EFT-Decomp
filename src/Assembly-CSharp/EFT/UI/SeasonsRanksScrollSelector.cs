// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A4D")]
public class SeasonsRanksScrollSelector : UIElement
{
    [Token(Token = "0x2003A4E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass16_0
    {
        [Token(Token = "0x4012D58")]
        [FieldOffset(Offset = "0x10")]
        public SeasonsRanksScrollSelector _003C_003E4__this;

        [Token(Token = "0x4012D59")]
        [FieldOffset(Offset = "0x18")]
        public int index;

        [Token(Token = "0x60164AE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass16_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164AE token=0x60164AE RVA=0x6C2000");
        }

        [Token(Token = "0x60164AF")]
        [Address(RVA = "0x1623160", Offset = "0x1621B60", VA = "0x181623160")]
        internal void _003CDoSelectElement_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164AF token=0x60164AF RVA=0x1623160");
        }
    }

    [Token(Token = "0x2003A4F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_0
    {
        [Token(Token = "0x4012D5A")]
        [FieldOffset(Offset = "0x10")]
        public RectTransform item;

        [Token(Token = "0x4012D5B")]
        [FieldOffset(Offset = "0x18")]
        public SeasonsRanksScrollSelector _003C_003E4__this;

        [Token(Token = "0x60164B0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164B0 token=0x60164B0 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2003A50")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass17_1
    {
        [Token(Token = "0x4012D5C")]
        [FieldOffset(Offset = "0x10")]
        public float middleX;

        [Token(Token = "0x4012D5D")]
        [FieldOffset(Offset = "0x14")]
        public float edgeDist;

        [Token(Token = "0x4012D5E")]
        [FieldOffset(Offset = "0x18")]
        public Vector2 sizeDelta;

        [Token(Token = "0x4012D5F")]
        [FieldOffset(Offset = "0x20")]
        public _003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x60164B1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass17_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164B1 token=0x60164B1 RVA=0x6C2000");
        }

        [Token(Token = "0x60164B2")]
        [Address(RVA = "0x16231F0", Offset = "0x1621BF0", VA = "0x1816231F0")]
        internal void _003CDoMoveItem_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164B2 token=0x60164B2 RVA=0x16231F0");
        }
    }

    [Token(Token = "0x4012D4C")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private SeasonsRanksScrollSelectorItem _viewTemplate;

    [Token(Token = "0x4012D4D")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Transform _root;

    [Token(Token = "0x4012D4E")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private List<RectTransform> _anchors;

    [Token(Token = "0x4012D4F")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private List<Sprite> _sprites;

    [Token(Token = "0x4012D50")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private Vector2 _highlightSize;

    [Token(Token = "0x4012D51")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Vector2 _normalSize;

    [Token(Token = "0x4012D52")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private AnimationCurve _sizeCurve;

    [Token(Token = "0x4012D53")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private float _tweenTime;

    [Token(Token = "0x4012D54")]
    [FieldOffset(Offset = "0xB0")]
    private List<RectTransform> _instances;

    [Token(Token = "0x4012D55")]
    [FieldOffset(Offset = "0xB8")]
    private int _selectedIndex;

    [Token(Token = "0x4012D56")]
    [FieldOffset(Offset = "0xC0")]
    private int[] _itemPositions;

    [Token(Token = "0x4012D57")]
    [FieldOffset(Offset = "0xC8")]
    private Tween _activeTween;

    [Token(Token = "0x17003985")]
    private int MiddleTransformIndex
    {
        [Token(Token = "0x60164A7")]
        [Address(RVA = "0x16216D0", Offset = "0x16200D0", VA = "0x1816216D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164A7 token=0x60164A7 RVA=0x16216D0"); }
    }

    [Token(Token = "0x60164A8")]
    [Address(RVA = "0x1621720", Offset = "0x1620120", VA = "0x181621720")]
    public void Show(int selectedIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164A8 token=0x60164A8 RVA=0x1621720");
    }

    [Token(Token = "0x60164A9")]
    [Address(RVA = "0x1621BA0", Offset = "0x16205A0", VA = "0x181621BA0")]
    private void SelectElement(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164A9 token=0x60164A9 RVA=0x1621BA0");
    }

    [Token(Token = "0x60164AA")]
    [Address(RVA = "0x16223D0", Offset = "0x1620DD0", VA = "0x1816223D0")]
    private void DoSelectElement(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164AA token=0x60164AA RVA=0x16223D0");
    }

    [Token(Token = "0x60164AB")]
    [Address(RVA = "0x1622780", Offset = "0x1621180", VA = "0x181622780")]
    private Tween DoMoveItem(int itemIndex, int delta)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164AB token=0x60164AB RVA=0x1622780");
    }

    [Token(Token = "0x60164AC")]
    [Address(RVA = "0x1622DA0", Offset = "0x16217A0", VA = "0x181622DA0")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164AC token=0x60164AC RVA=0x1622DA0");
    }

    [Token(Token = "0x60164AD")]
    [Address(RVA = "0x1623090", Offset = "0x1621A90", VA = "0x181623090")]
    public SeasonsRanksScrollSelector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164AD token=0x60164AD RVA=0x1623090");
    }
}
