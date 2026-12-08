// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003C68")]
[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class LayoutElementTranslator : UIBehaviour, ILayoutElement
{
    [Token(Token = "0x401384C")]
    [FieldOffset(Offset = "0x20")]
    public Component Source;

    [Token(Token = "0x401384D")]
    [FieldOffset(Offset = "0x28")]
    private UnityEngine.Object _cachedSource;

    [Token(Token = "0x401384E")]
    [FieldOffset(Offset = "0x30")]
    private ILayoutElement _cachedLayout;

    [Token(Token = "0x17003A56")]
    private ILayoutElement Layout
    {
        [Token(Token = "0x6016F60")]
        [Address(RVA = "0x1747F20", Offset = "0x1746920", VA = "0x181747F20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F60 token=0x6016F60 RVA=0x1747F20"); }
    }

    [Token(Token = "0x17003A57")]
    private bool IsLayoutElement
    {
        [Token(Token = "0x6016F61")]
        [Address(RVA = "0x1748050", Offset = "0x1746A50", VA = "0x181748050")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F61 token=0x6016F61 RVA=0x1748050"); }
    }

    [Token(Token = "0x17003A58")]
    private bool IsNotLayoutElement
    {
        [Token(Token = "0x6016F62")]
        [Address(RVA = "0x1748070", Offset = "0x1746A70", VA = "0x181748070")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F62 token=0x6016F62 RVA=0x1748070"); }
    }

    [Token(Token = "0x17003A59")]
    public float minWidth
    {
        [Token(Token = "0x6016F65")]
        [Address(RVA = "0x1748170", Offset = "0x1746B70", VA = "0x181748170", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F65 token=0x6016F65 RVA=0x1748170"); }
    }

    [Token(Token = "0x17003A5A")]
    public float preferredWidth
    {
        [Token(Token = "0x6016F66")]
        [Address(RVA = "0x17481E0", Offset = "0x1746BE0", VA = "0x1817481E0", Slot = "20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F66 token=0x6016F66 RVA=0x17481E0"); }
    }

    [Token(Token = "0x17003A5B")]
    public float flexibleWidth
    {
        [Token(Token = "0x6016F67")]
        [Address(RVA = "0x1748250", Offset = "0x1746C50", VA = "0x181748250", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F67 token=0x6016F67 RVA=0x1748250"); }
    }

    [Token(Token = "0x17003A5C")]
    public float minHeight
    {
        [Token(Token = "0x6016F68")]
        [Address(RVA = "0x17482C0", Offset = "0x1746CC0", VA = "0x1817482C0", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F68 token=0x6016F68 RVA=0x17482C0"); }
    }

    [Token(Token = "0x17003A5D")]
    public float preferredHeight
    {
        [Token(Token = "0x6016F69")]
        [Address(RVA = "0x1748330", Offset = "0x1746D30", VA = "0x181748330", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F69 token=0x6016F69 RVA=0x1748330"); }
    }

    [Token(Token = "0x17003A5E")]
    public float flexibleHeight
    {
        [Token(Token = "0x6016F6A")]
        [Address(RVA = "0x17483A0", Offset = "0x1746DA0", VA = "0x1817483A0", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F6A token=0x6016F6A RVA=0x17483A0"); }
    }

    [Token(Token = "0x17003A5F")]
    public int layoutPriority
    {
        [Token(Token = "0x6016F6B")]
        [Address(RVA = "0x1748410", Offset = "0x1746E10", VA = "0x181748410", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F6B token=0x6016F6B RVA=0x1748410"); }
    }

    [Token(Token = "0x6016F63")]
    [Address(RVA = "0x1748090", Offset = "0x1746A90", VA = "0x181748090", Slot = "17")]
    public void CalculateLayoutInputHorizontal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F63 token=0x6016F63 RVA=0x1748090");
    }

    [Token(Token = "0x6016F64")]
    [Address(RVA = "0x1748100", Offset = "0x1746B00", VA = "0x181748100", Slot = "18")]
    public void CalculateLayoutInputVertical()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F64 token=0x6016F64 RVA=0x1748100");
    }

    [Token(Token = "0x6016F6C")]
    [Address(RVA = "0x1748480", Offset = "0x1746E80", VA = "0x181748480", Slot = "5")]
    protected override void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F6C token=0x6016F6C RVA=0x1748480");
    }

    [Token(Token = "0x6016F6D")]
    [Address(RVA = "0x1748480", Offset = "0x1746E80", VA = "0x181748480", Slot = "12")]
    protected override void OnTransformParentChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F6D token=0x6016F6D RVA=0x1748480");
    }

    [Token(Token = "0x6016F6E")]
    [Address(RVA = "0x1748480", Offset = "0x1746E80", VA = "0x181748480", Slot = "7")]
    protected override void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F6E token=0x6016F6E RVA=0x1748480");
    }

    [Token(Token = "0x6016F6F")]
    [Address(RVA = "0x1748480", Offset = "0x1746E80", VA = "0x181748480", Slot = "13")]
    protected override void OnDidApplyAnimationProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F6F token=0x6016F6F RVA=0x1748480");
    }

    [Token(Token = "0x6016F70")]
    [Address(RVA = "0x1748480", Offset = "0x1746E80", VA = "0x181748480", Slot = "11")]
    protected override void OnBeforeTransformParentChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F70 token=0x6016F70 RVA=0x1748480");
    }

    [Token(Token = "0x6016F71")]
    [Address(RVA = "0x1748490", Offset = "0x1746E90", VA = "0x181748490")]
    private void SetDirty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F71 token=0x6016F71 RVA=0x1748490");
    }

    [Token(Token = "0x6016F72")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public LayoutElementTranslator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016F72 token=0x6016F72 RVA=0x6C3700");
    }
}
