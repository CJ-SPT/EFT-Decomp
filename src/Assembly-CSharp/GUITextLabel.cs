// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000EB1")]
internal class GUITextLabel
{
    [Token(Token = "0x2000EB2")]
    public enum XAlignment
    {
        [Token(Token = "0x4005B13")]
        Left,

        [Token(Token = "0x4005B14")]
        Center,

        [Token(Token = "0x4005B15")]
        Right,
    }

    [Token(Token = "0x2000EB3")]
    public enum YAlignment
    {
        [Token(Token = "0x4005B17")]
        Top,

        [Token(Token = "0x4005B18")]
        Center,

        [Token(Token = "0x4005B19")]
        Bottom,
    }

    [Token(Token = "0x4005B0A")]
    [FieldOffset(Offset = "0x10")]
    private GUIStyle _style;

    [Token(Token = "0x4005B0B")]
    [FieldOffset(Offset = "0x18")]
    private XAlignment _xAlig;

    [Token(Token = "0x4005B0C")]
    [FieldOffset(Offset = "0x1C")]
    private YAlignment _yAlig;

    [Token(Token = "0x4005B0D")]
    [FieldOffset(Offset = "0x20")]
    private Vector2 _pos;

    [Token(Token = "0x4005B0E")]
    [FieldOffset(Offset = "0x28")]
    private Vector2 _size;

    [Token(Token = "0x4005B0F")]
    [FieldOffset(Offset = "0x30")]
    private Rect _rect;

    [Token(Token = "0x4005B10")]
    [FieldOffset(Offset = "0x40")]
    private bool _relatively;

    [Token(Token = "0x4005B11")]
    [FieldOffset(Offset = "0x48")]
    public string Text;

    [Token(Token = "0x17000F72")]
    public TextAnchor TextAnchor
    {
        [Token(Token = "0x60063F4")]
        [Address(RVA = "0x20710D0", Offset = "0x206FAD0", VA = "0x1820710D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063F4 token=0x60063F4 RVA=0x20710D0"); }
        [Token(Token = "0x60063F5")]
        [Address(RVA = "0x20710F0", Offset = "0x206FAF0", VA = "0x1820710F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063F5 token=0x60063F5 RVA=0x20710F0"); }
    }

    [Token(Token = "0x60063F6")]
    [Address(RVA = "0x2071110", Offset = "0x206FB10", VA = "0x182071110")]
    public GUITextLabel(XAlignment xAlig, YAlignment yAlig, Vector2 pos, Vector2 size, bool relatively = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063F6 token=0x60063F6 RVA=0x2071110");
    }

    [Token(Token = "0x60063F7")]
    [Address(RVA = "0x2071420", Offset = "0x206FE20", VA = "0x182071420")]
    private void UpdateSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063F7 token=0x60063F7 RVA=0x2071420");
    }

    [Token(Token = "0x60063F8")]
    [Address(RVA = "0x2071550", Offset = "0x206FF50", VA = "0x182071550")]
    public void Draw()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060063F8 token=0x60063F8 RVA=0x2071550");
    }
}
