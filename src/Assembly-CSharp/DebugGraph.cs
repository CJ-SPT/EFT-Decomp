// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000CDB")]
public class DebugGraph
{
    [Token(Token = "0x2000CDC")]
    private class Value
    {
        [Token(Token = "0x4004C7E")]
        [FieldOffset(Offset = "0x10")]
        public Color color;

        [Token(Token = "0x4004C7F")]
        [FieldOffset(Offset = "0x20")]
        public float val;

        [Token(Token = "0x4004C80")]
        [FieldOffset(Offset = "0x24")]
        private int lastVal;

        [Token(Token = "0x60058C6")]
        [Address(RVA = "0x1F2FE90", Offset = "0x1F2E890", VA = "0x181F2FE90")]
        public Value(Color color)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058C6 token=0x60058C6 RVA=0x1F2FE90");
        }

        [Token(Token = "0x60058C7")]
        [Address(RVA = "0x1F2FEA0", Offset = "0x1F2E8A0", VA = "0x181F2FEA0")]
        public void Drawe(Color[] colors, DebugGraph G)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058C7 token=0x60058C7 RVA=0x1F2FEA0");
        }
    }

    [Token(Token = "0x4004C72")]
    [FieldOffset(Offset = "0x10")]
    public Color BackGround;

    [Token(Token = "0x4004C73")]
    [FieldOffset(Offset = "0x20")]
    public Color CenterLine;

    [Token(Token = "0x4004C74")]
    [FieldOffset(Offset = "0x30")]
    public float Scale;

    [Token(Token = "0x4004C75")]
    [FieldOffset(Offset = "0x34")]
    public Rect Rect;

    [Token(Token = "0x4004C76")]
    [FieldOffset(Offset = "0x44")]
    public bool DrawCenterLine;

    [Token(Token = "0x4004C77")]
    [FieldOffset(Offset = "0x48")]
    private Texture2D _tex;

    [Token(Token = "0x4004C78")]
    [FieldOffset(Offset = "0x50")]
    private int _t;

    [Token(Token = "0x4004C79")]
    [FieldOffset(Offset = "0x54")]
    private int _h;

    [Token(Token = "0x4004C7A")]
    [FieldOffset(Offset = "0x58")]
    private int _ch;

    [Token(Token = "0x4004C7B")]
    [FieldOffset(Offset = "0x5C")]
    private int _w;

    [Token(Token = "0x4004C7C")]
    [FieldOffset(Offset = "0x60")]
    private Value[] _vals;

    [Token(Token = "0x4004C7D")]
    [FieldOffset(Offset = "0x68")]
    private bool _needToUpdate;

    [Token(Token = "0x17000D75")]
    public float this[int index]
    {
        [Token(Token = "0x60058C0")]
        [Address(RVA = "0x1F2F820", Offset = "0x1F2E220", VA = "0x181F2F820")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058C0 token=0x60058C0 RVA=0x1F2F820"); }
        [Token(Token = "0x60058C1")]
        [Address(RVA = "0x1F2F860", Offset = "0x1F2E260", VA = "0x181F2F860")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058C1 token=0x60058C1 RVA=0x1F2F860"); }
    }

    [Token(Token = "0x60058C2")]
    [Address(RVA = "0x1F2F8A0", Offset = "0x1F2E2A0", VA = "0x181F2F8A0")]
    public DebugGraph(Rect rect, float scale, params Color[] colors)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058C2 token=0x60058C2 RVA=0x1F2F8A0");
    }

    [Token(Token = "0x60058C3")]
    [Address(RVA = "0x1F2FBD0", Offset = "0x1F2E5D0", VA = "0x181F2FBD0")]
    public void OnGUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058C3 token=0x60058C3 RVA=0x1F2FBD0");
    }

    [Token(Token = "0x60058C4")]
    [Address(RVA = "0x1F2FC60", Offset = "0x1F2E660", VA = "0x181F2FC60")]
    private int Val(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058C4 token=0x60058C4 RVA=0x1F2FC60");
    }

    [Token(Token = "0x60058C5")]
    [Address(RVA = "0x1F2FC90", Offset = "0x1F2E690", VA = "0x181F2FC90")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060058C5 token=0x60058C5 RVA=0x1F2FC90");
    }
}
